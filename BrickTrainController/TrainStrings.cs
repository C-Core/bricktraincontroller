using System.Resources;

namespace BrickTrainController;

public static class TrainStrings
{
    private static readonly ResourceManager Resources = new("BrickTrainController.Resources.TrainStrings", typeof(TrainStrings).Assembly);

    public static string Title => GetString(nameof(Title));
    public static string Introduction => GetString(nameof(Introduction));
    public static string Import => GetString(nameof(Import));
    public static string EmptyState => GetString(nameof(EmptyState));
    public static string PickTitle => GetString(nameof(PickTitle));
    public static string ErrorTitle => GetString(nameof(ErrorTitle));
    public static string ErrorFormat => GetString(nameof(ErrorFormat));
    public static string TrainFormat => GetString(nameof(TrainFormat));
    public static string DeviceFormat => GetString(nameof(DeviceFormat));
    public static string DriveFormat => GetString(nameof(DriveFormat));
    public static string LightsFormat => GetString(nameof(LightsFormat));
    public static string Inverted => GetString(nameof(Inverted));
    public static string Remove => GetString(nameof(Remove));
    public static string RemovePrompt => GetString(nameof(RemovePrompt));
    public static string Cancel => GetString(nameof(Cancel));
    public static string Ok => GetString(nameof(Ok));
    public static string AvailableDevices => GetString(nameof(AvailableDevices));
    public static string ScanDescription => GetString(nameof(ScanDescription));
    public static string Scan => GetString(nameof(Scan));
    public static string Scanning => GetString(nameof(Scanning));
    public static string ScanInitial => GetString(nameof(ScanInitial));
    public static string ScanNoDevices => GetString(nameof(ScanNoDevices));
    public static string ScanComplete => GetString(nameof(ScanComplete));
    public static string ScanInterrupted => GetString(nameof(ScanInterrupted));
    public static string ScanFailed => GetString(nameof(ScanFailed));
    public static string BluetoothOff => GetString(nameof(BluetoothOff));
    public static string BluetoothPermissionDenied => GetString(nameof(BluetoothPermissionDenied));
    public static string DiscoveredDevice => GetString(nameof(DiscoveredDevice));
    public static string UnnamedDevice => GetString(nameof(UnnamedDevice));

    private static string GetString(string name) =>
        Resources.GetString(name) ?? throw new MissingManifestResourceException($"Missing train UI string: {name}");
}
