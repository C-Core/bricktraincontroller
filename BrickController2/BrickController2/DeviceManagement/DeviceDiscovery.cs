using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BrickController2.PlatformServices.BluetoothLE;

namespace BrickController2.DeviceManagement;

/// <summary>Discovers supported Bluetooth devices without saving them.</summary>
public sealed class DeviceDiscovery
{
    private readonly IBluetoothDeviceManager _scanner;

    public DeviceDiscovery(IBluetoothLEService bluetooth, IEnumerable<IBluetoothLEDeviceManager> managers,
        IEnumerable<IBluetoothLEAdvertiserDeviceScanInfo> advertisingScanners)
    {
        _scanner = new BluetoothDeviceManager(bluetooth, managers, advertisingScanners);
    }

    public Task<bool> IsBluetoothOnAsync() => _scanner.IsBluetoothOnAsync();

    public Task<bool> ScanAsync(Action<FoundDevice> onFound, CancellationToken cancellationToken) =>
        _scanner.ScanAsync((type, name, address, data) =>
        {
            onFound(new FoundDevice(type, name, address, data));
            return Task.CompletedTask;
        }, cancellationToken);
}
