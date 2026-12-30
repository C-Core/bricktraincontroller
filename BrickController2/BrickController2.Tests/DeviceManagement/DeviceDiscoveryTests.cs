using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BrickController2.DeviceManagement;
using BrickController2.DeviceManagement.Lego;
using BrickController2.PlatformServices.BluetoothLE;
using FluentAssertions;
using Moq;
using Xunit;
using static BrickController2.Protocols.BluetoothLowEnergy;

namespace BrickController2.Tests.DeviceManagement;

public class DeviceDiscoveryTests
{
    [Fact]
    public async Task ScanAsync_RecognizedAndUnrecognizedAdvertisements_ReportsOnlyRecognizedDevice()
    {
        // Arrange
        var bluetooth = new Mock<IBluetoothLEService>();
        bluetooth.Setup(service => service.IsBluetoothOnAsync()).ReturnsAsync(true);
        bluetooth.Setup(service => service.IsBluetoothLEAdvertisingSupportedAsync()).ReturnsAsync(false);
        bluetooth.Setup(service => service.ScanDevicesAsync(It.IsAny<Action<ScanResult>>(), It.IsAny<CancellationToken>()))
            .Returns((Action<ScanResult> callback, CancellationToken _) =>
            {
                callback(new ScanResult("Train Hub", "AA:BB", new Dictionary<byte, byte[]> { [ADTYPE_MANUFACTURER_SPECIFIC] = [0x97, 0x03, 0, 0x41] }));
                callback(new ScanResult("Other", "CC:DD", new Dictionary<byte, byte[]>()));
                return Task.FromResult(true);
            });
        var discovery = new DeviceDiscovery(bluetooth.Object, [new LegoDeviceManager()], []);
        var found = new List<FoundDevice>();

        // Act
        var success = await discovery.ScanAsync(found.Add, TestContext.Current.CancellationToken);

        // Assert
        success.Should().BeTrue();
        found.Should().ContainSingle();
        found[0].DeviceType.Should().Be(DeviceType.PoweredUp);
        found[0].DeviceName.Should().Be("Train Hub");
        found[0].DeviceAddress.Should().Be("AA:BB");
        found[0].ManufacturerData.Should().Equal(0x97, 0x03, 0, 0x41);
    }

    [Fact]
    public async Task ScanAsync_PlatformScanFails_ReturnsFalse()
    {
        // Arrange
        var bluetooth = new Mock<IBluetoothLEService>();
        bluetooth.Setup(service => service.IsBluetoothOnAsync()).ReturnsAsync(true);
        bluetooth.Setup(service => service.IsBluetoothLEAdvertisingSupportedAsync()).ReturnsAsync(false);
        bluetooth.Setup(service => service.ScanDevicesAsync(It.IsAny<Action<ScanResult>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var discovery = new DeviceDiscovery(bluetooth.Object, [], []);
        var found = new List<FoundDevice>();

        // Act
        var success = await discovery.ScanAsync(found.Add, TestContext.Current.CancellationToken);

        // Assert
        success.Should().BeFalse();
        found.Should().BeEmpty();
    }

    [Fact]
    public async Task ScanAsync_Cancellation_StopsPlatformScanner()
    {
        // Arrange
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var bluetooth = new Mock<IBluetoothLEService>();
        bluetooth.Setup(service => service.IsBluetoothOnAsync()).ReturnsAsync(true);
        bluetooth.Setup(service => service.IsBluetoothLEAdvertisingSupportedAsync()).ReturnsAsync(false);
        bluetooth.Setup(service => service.ScanDevicesAsync(It.IsAny<Action<ScanResult>>(), It.IsAny<CancellationToken>()))
            .Returns(async (Action<ScanResult> _, CancellationToken token) =>
            {
                started.SetResult();
                await Task.Delay(Timeout.Infinite, token);
                return true;
            });
        var discovery = new DeviceDiscovery(bluetooth.Object, [], []);

        // Act
        var scan = discovery.ScanAsync(_ => { }, cancellation.Token);
        await started.Task.WaitAsync(TestContext.Current.CancellationToken);
        cancellation.Cancel();

        // Assert
        (await scan.WaitAsync(TestContext.Current.CancellationToken)).Should().BeTrue();
        bluetooth.Verify(service => service.ScanDevicesAsync(It.IsAny<Action<ScanResult>>(), cancellation.Token), Times.Once);
    }
}
