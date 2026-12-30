# BrickController 2

Cross platform mobile application for controlling your creations using a bluetooth gamepad.

## Brick Train Controller

`BrickTrainController` is a separate MAUI app for Windows and Android. Set it as the startup project in Visual Studio and select the Windows or Android target to run it. Device connections and controls are not implemented.

### Discover nearby devices

Choose **Scan for devices** on the start page. The app scans for ten seconds and lists recognized nearby Bluetooth devices with their type and address; Android may ask for Bluetooth or location permissions. Turn on the device and put it in discovery mode first. Scanning is limited to recognizable advertisements supported by BrickController, so devices that require manual configuration (including some Mould King and PowerBox devices) and non-Bluetooth devices will not appear. Results are not saved and do not imply that a connection is active. Addresses may differ between platforms or change for some devices.

### Train configurations

Create a JSON file for each train, using [example-train.json](BrickTrainController/Resources/Raw/example-train.json) as a starting point. Set a unique train `id` and `name`, then list devices with unique `id`, `type`, and `address` values. Each `drive` or optional `lights` entry refers to a device ID and an output; `inverted` defaults to `false`. At least one device and one drive output are required, and an output cannot be assigned twice. Device types, addresses and output names are not yet checked against hardware capabilities.

Choose **Import or update train** in the app and select the file using the system picker (on Android, make the file available through Files first). The app saves a private copy and loads it on startup. Reimport a file with the same train ID to replace that train's saved configuration; editing the original file alone does not update the copy. Invalid imports leave saved configurations unchanged. Errors in stored files are displayed, and the affected copies can be removed from the app before importing again. The example is not automatically imported and its device address must be replaced.

## Documentation

See the [user guide](doc/en/README.md) for help on [devices](doc/en/README.md#devices) and [pages](doc/en/README.md#pages) of the app. Other languages are listed in [doc/README.md](doc/README.md). The same help is available inside the app.

## Supported platforms

- Android 5.0+
- iOS 12.2+
- Windows 10 version 1809 or higher
- Windows 11

## Supported receivers

- SBrick - both normal and plus (output only)
- SBrick Light
- BuWizz 1
- BuWizz 2
- BuWizz 3
- Lego PowerFunctions infrared receiver on Android devices having IR emitter
- Lego Powered-Up hub
- Lego Boost Hub
- Lego Technic Hub
- Lego WeDo 2.0 Smart Hub
- Lego Technic Move Hub
- Lego Duplo Train Hub
- Circuit Cubes
- Mould King DIY Module
- Mould King 3.0 Powered Module
- Mould King 3.8 Powered Module
- Mould King 4.0 Powered Module
- Mould King 5.0 Powered Module
- Mould King 6.0 Powered Module
- CaDA Race Car
- PFx Brick
- JieStar 4 Channel Smart Creative Module
- JieStar 8 Channel Smart Creative Module
- PowerBox MBattery
- PowerBox A Series

## Supported controllers
- Generic Bluetooth / USB gamepads
- LEGO® Power Functions infrared remotes (part numbers 8885 and 8879) — requires an Android device with an IR emitter
- LEGO® Powered Up Remote (part number 88010)
- Built-in motion sensor — when supported by the device

## Project details

BrickController 2 is a MAUI application and can be compiled using Visual Studio 2026 (Professional, Enterprise and Community Editions)
or Visual Studio for Mac.

## 3rd party libraries used

- [Autofac IOC container](https://github.com/autofac/Autofac)
- [Markdig](https://github.com/xoofx/markdig)
- [SQLite-Net-Extensions Async](https://bitbucket.org/twincoders/sqlite-net-extensions)
- [ZXing.Net.Maui](https://github.com/Redth/ZXing.Net.Maui)

## Additional resources used
- [Material Icons](https://github.com/google/material-design-icons/blob/master/font/MaterialIconsOutlined-Regular.otf) - [Apache-2.0 license](https://github.com/google/material-design-icons?tab=Apache-2.0-1-ov-file)

## Author

István Murvai
