using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.Bluetooth.LE;
using Android.Runtime;

namespace BrickController2.Droid.PlatformServices.BluetoothLE
{
    public class BluetoothLEScanner : ScanCallback
    {
        private readonly Action<BrickController2.PlatformServices.BluetoothLE.ScanResult> _scanCallback;
        private readonly TaskCompletionSource<bool> _failed = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public BluetoothLEScanner(Action<BrickController2.PlatformServices.BluetoothLE.ScanResult> scanCallback)
        {
            _scanCallback = scanCallback;
        }

        public Task<bool> Failure => _failed.Task;

        public override void OnScanResult([GeneratedEnum] ScanCallbackType callbackType, ScanResult? result)
        {
            if (result is null ||
                result.ScanRecord is null)
            {
                return;
            }

            var bytes = result.ScanRecord.GetBytes();
            if (bytes is null)
            {
                return;
            }

            var advertismentData = ScanRecordProcessor.GetAdvertismentData(bytes);
            _scanCallback(new BrickController2.PlatformServices.BluetoothLE.ScanResult(result.Device?.Name, result.Device?.Address, advertismentData));
        }

        public override void OnBatchScanResults(IList<ScanResult>? results)
        {
            if (results is null)
            {
                return;
            }

            foreach (var result in results)
            {
                if (result is not null)
                {
                    OnScanResult(ScanCallbackType.AllMatches, result);
                }
            }
        }

        public override void OnScanFailed([GeneratedEnum] ScanFailure errorCode)
        {
            _failed.TrySetResult(false);
        }
    }
}