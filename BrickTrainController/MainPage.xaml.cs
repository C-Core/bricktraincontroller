using System.Text.Json;
using BrickTrainController.Core;
using DeviceType = BrickController2.DeviceManagement.DeviceType;
#if ANDROID
using BrickController2.Droid.PlatformServices.Permission;
#endif

namespace BrickTrainController;

public partial class MainPage : ContentPage
{
	private readonly TrainConfigurationStore _store = new(Path.Combine(FileSystem.Current.AppDataDirectory, "trains"));
	private readonly Dictionary<(DeviceType Type, string Address), Label> _discoveredDevices = [];
	private CancellationTokenSource? _scanCancellation;
	private bool _scanInterrupted;
	private bool _busy;

	public MainPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (!_busy)
			await RunAsync(RefreshAsync);
	}

	protected override void OnDisappearing()
	{
		if (_scanCancellation is not null)
		{
			_scanInterrupted = true;
			_scanCancellation.Cancel();
		}
		base.OnDisappearing();
	}

	private async void OnScanClicked(object? sender, EventArgs e)
	{
		if (_scanCancellation is not null)
			return;

		using var cancellation = new CancellationTokenSource();
		_scanCancellation = cancellation;
		_scanInterrupted = false;
		ScanButton.IsEnabled = false;
		DevicesLayout.Children.Clear();
		_discoveredDevices.Clear();
		ScanStatusLabel.Text = TrainStrings.Scanning;
		try
		{
#if ANDROID
			var permission = await new BluetoothPermission().RequestAsync();
			if (permission != PermissionStatus.Granted)
			{
				ScanStatusLabel.Text = TrainStrings.BluetoothPermissionDenied;
				return;
			}
#endif
			if (cancellation.IsCancellationRequested)
				return;
			var discovery = DeviceDiscoveryFactory.Create();
			if (!await discovery.IsBluetoothOnAsync())
			{
				ScanStatusLabel.Text = TrainStrings.BluetoothOff;
				return;
			}
			if (cancellation.IsCancellationRequested)
				return;

			cancellation.CancelAfter(TimeSpan.FromSeconds(10));
			var success = await discovery.ScanAsync(device => MainThread.BeginInvokeOnMainThread(() =>
			{
				if (_scanCancellation != cancellation || cancellation.IsCancellationRequested || string.IsNullOrWhiteSpace(device.DeviceAddress))
					return;
				var key = (device.DeviceType, device.DeviceAddress);
				if (!_discoveredDevices.TryGetValue(key, out var label))
				{
					label = new Label();
					_discoveredDevices.Add(key, label);
					DevicesLayout.Children.Add(new Border { Padding = 12, Content = label });
				}
				else if (string.IsNullOrWhiteSpace(device.DeviceName))
				{
					return;
				}
				label.Text = string.Format(TrainStrings.DiscoveredDevice,
					string.IsNullOrWhiteSpace(device.DeviceName) ? TrainStrings.UnnamedDevice : device.DeviceName,
					device.DeviceType, device.DeviceAddress);
			}), cancellation.Token);
			ScanStatusLabel.Text = !success ? TrainStrings.ScanFailed :
				_discoveredDevices.Count == 0 ? TrainStrings.ScanNoDevices : TrainStrings.ScanComplete;
		}
		catch (Exception ex) when (ex is PermissionException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException)
		{
			ScanStatusLabel.Text = string.Format(TrainStrings.ErrorFormat, TrainStrings.ScanFailed, ex.Message);
		}
		finally
		{
			if (_scanInterrupted)
				ScanStatusLabel.Text = TrainStrings.ScanInterrupted;
			_scanCancellation = null;
			ScanButton.IsEnabled = true;
		}
	}

	private async void OnImportClicked(object? sender, EventArgs e)
	{
		await RunAsync(async () =>
		{
			var file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = TrainStrings.PickTitle });
			if (file is null)
				return;

			await using var stream = await file.OpenReadAsync();
			using var reader = new StreamReader(stream);
			var json = await reader.ReadToEndAsync();
			await _store.ImportAsync(json);
			await RefreshAsync();
		});
	}

	private async Task RefreshAsync()
	{
		var result = await _store.LoadAsync();
		TrainsLayout.Children.Clear();
		StatusLabel.Text = result.Trains.Count == 0 ? TrainStrings.EmptyState : string.Empty;

		foreach (var stored in result.Trains)
		{
			var train = stored.Configuration;
			var details = new VerticalStackLayout { Spacing = 4 };
			details.Children.Add(new Label { Text = string.Format(TrainStrings.TrainFormat, train.Name, train.Id), FontAttributes = FontAttributes.Bold });
			foreach (var device in train.Devices!)
				details.Children.Add(new Label { Text = string.Format(TrainStrings.DeviceFormat, device!.Id, device.Type) });
			details.Children.Add(new Label { Text = string.Format(TrainStrings.DriveFormat, FormatOutputs(train.Drive!)) });
			if (train.Lights is { Count: > 0 })
				details.Children.Add(new Label { Text = string.Format(TrainStrings.LightsFormat, FormatOutputs(train.Lights)) });
			TrainsLayout.Children.Add(new Border { Padding = 12, Content = details });
		}

		foreach (var error in result.Errors)
		{
			var details = new VerticalStackLayout { Spacing = 4 };
			details.Children.Add(new Label { Text = string.Format(TrainStrings.ErrorFormat, Path.GetFileName(error.FilePath), error.Message) });
			var remove = new Button { Text = TrainStrings.Remove };
			remove.Clicked += async (_, _) => await RemoveInvalidFileAsync(error.FilePath);
			details.Children.Add(remove);
			TrainsLayout.Children.Add(new Border { Padding = 12, Content = details });
		}
	}

	private static string FormatOutputs(IEnumerable<TrainOutput?> outputs) => string.Join(", ", outputs.Select(output =>
		$"{output!.Device}/{output.Output}" + (output.Inverted ? $" ({TrainStrings.Inverted})" : string.Empty)));

	private async Task RemoveInvalidFileAsync(string path)
	{
		if (_busy || !await DisplayAlertAsync(TrainStrings.ErrorTitle, string.Format(TrainStrings.RemovePrompt, Path.GetFileName(path)), TrainStrings.Remove, TrainStrings.Cancel))
			return;

		await RunAsync(async () =>
		{
			File.Delete(path);
			await RefreshAsync();
		});
	}

	private async Task RunAsync(Func<Task> action)
	{
		if (_busy)
			return;

		_busy = true;
		ImportButton.IsEnabled = false;
		try
		{
			await action();
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or TrainConfigurationException or PermissionException or NotSupportedException)
		{
			await DisplayAlertAsync(TrainStrings.ErrorTitle, ex.Message, TrainStrings.Ok);
		}
		finally
		{
			ImportButton.IsEnabled = true;
			_busy = false;
		}
	}
}
