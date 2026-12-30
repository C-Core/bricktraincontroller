using BrickController2.DeviceManagement;
using BrickController2.DeviceManagement.BuWizz;
using BrickController2.DeviceManagement.CaDA;
using BrickController2.DeviceManagement.FxBricks;
using BrickController2.DeviceManagement.Lego;
using BrickController2.DeviceManagement.MouldKing;
using BrickController2.PlatformServices.BluetoothLE;
using BrickController2.UI.Services.AppIdentifier;
using BrickController2.UI.Services.Preferences;
#if ANDROID
using BrickController2.Droid.PlatformServices.BluetoothLE;
using BrickController2.Droid.PlatformServices.DeviceManagement.CaDA;
#elif WINDOWS
using BrickController2.Windows.PlatformServices.BluetoothLE;
using BrickController2.Windows.PlatformServices.DeviceManagement.CaDA;
using Microsoft.Extensions.Logging.Abstractions;
#endif

namespace BrickTrainController;

internal static class DeviceDiscoveryFactory
{
    public static DeviceDiscovery Create()
    {
#if ANDROID
        IBluetoothLEService bluetooth = new BluetoothLEService(Android.App.Application.Context);
#elif WINDOWS
        IBluetoothLEService bluetooth = new BleService(NullLogger<BleService>.Instance);
#else
#error Unsupported platform
#endif
        var identifier = new AppIdentifierService(new PreferencesService());
        var cada = new CaDADeviceManager(identifier, new CaDAPlatformService());
        IBluetoothLEDeviceManager[] managers =
        [
            new CircuitCubeDeviceManager(), new PfxBrickDeviceManager(), new LegoDeviceManager(),
            new BuWizzDeviceManager(), new SBrickDeviceManager(), new MouldKingDeviceManager(identifier), cada
        ];
        IBluetoothLEAdvertiserDeviceScanInfo[] advertisingScanners = [cada];
        return new DeviceDiscovery(bluetooth, managers, advertisingScanners);
    }
}
