<h1 align="center">Magic Keyboard for Windows</h1>

<p align="center">
  Use your Apple Magic Keyboard, Trackpad and Mouse on Windows, with Mac shortcuts and battery levels.
</p>

<p align="center">
  <a href="https://github.com/Chavda-Mitul/magic-keyboard/releases/download/v0.5.10-test.4/Magic-Keyboard-Windows-x64.zip"><b>⬇️ Download for Windows (x64)</b></a>
  &nbsp;·&nbsp; <a href="#install">Install</a>
  &nbsp;·&nbsp; <a href="#known-limits">Known limits</a>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/keyboard-dark.png">
    <img src="docs/images/keyboard-light.png" alt="Keyboard settings: Mac layout and globe key options" width="80%">
  </picture>
</p>

> [!NOTE]
> This is a modified build of [**Orchard**](https://github.com/jiaweing/orchard) by Jia Wei Ng, not the official version.
> It is a **test build**. For the official app, use the [original project](https://github.com/jiaweing/orchard/releases/latest).

## What it does

- **Mac shortcuts:** Command + C, Command + Tab, Command + Space and more work like on a Mac.
- **Top row keys:** brightness, media and volume, or plain F1 to F12.
- **Globe key:** use it as Ctrl or Fn (needs the optional driver).
- **Battery levels:** see every Apple device from the tray, with a low battery alert.
- **Trackpad gestures:** installs a Precision Touchpad driver, with Mac-style settings.

## What this build adds

- **2021 Magic Keyboards (Lightning):** added to the globe key driver.
- **Lock key locks your PC,** as it does on a Mac (needs the globe key driver).
- **Battery card:** pops up for 5 seconds when a device connects.
- **Switching keyboards:** corrects the first key you press after typing on another keyboard.
- **No automatic updates:** the original project's updates would replace this build.

## Screenshots

These show example devices.

| Battery panel | When a device connects |
| :---: | :---: |
| <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/battery-panel-dark.png"><img src="docs/images/battery-panel-light.png" alt="Battery panel with keyboard, trackpad and mouse levels" width="380"></picture> | <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/connected-card-dark.png"><img src="docs/images/connected-card-light.png" alt="Card showing a Magic Keyboard at 87 percent" width="380"></picture> |

| Devices | Trackpad |
| :---: | :---: |
| <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/devices-dark.png"><img src="docs/images/devices-light.png" alt="Devices settings" width="420"></picture> | <picture><source media="(prefers-color-scheme: dark)" srcset="docs/images/trackpad-dark.png"><img src="docs/images/trackpad-light.png" alt="Trackpad settings" width="420"></picture> |

## Install

You need Windows 10 or 11 on an Intel or AMD PC. The globe key driver needs Windows 11.

1. Download [**Magic-Keyboard-Windows-x64.zip**](https://github.com/Chavda-Mitul/magic-keyboard/releases/download/v0.5.10-test.4/Magic-Keyboard-Windows-x64.zip).
2. Right-click the zip and choose **Extract All**.
3. Open the extracted folder that has `install.ps1` in it. Click the address bar, type `powershell` and press Enter.
4. Run this:

   ```powershell
   powershell -ExecutionPolicy Bypass -File install.ps1
   ```

5. Pair your keyboard in **Windows Settings > Bluetooth & devices**, or plug it in.
6. Click the Orchard icon in the tray, next to the clock, to open the settings.

The app is not code-signed, so Windows may show a warning. If it does, choose **More info**, then **Run anyway**.

### Optional: globe key and lock key

Windows hides the globe key from apps, so it needs a small driver.

1. Open **Settings > Keyboard > Globe key** and install the driver.
2. Accept the administrator prompt and follow the steps in the PowerShell window.

If you don't confirm that the key works, the installer undoes its changes.

## Uninstall

If you installed the globe key or trackpad driver, remove it first in the Keyboard or Trackpad settings. Then run:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\Programs\Orchard\uninstall.ps1"
```

## Known limits

- **The globe key driver is not confirmed on 2021 keyboards yet.** Its first install on a real one failed and undid itself. A fix is included but has not been retried.
- **Magic Mouse:** pointer, clicks and battery level only. No scrolling, swipes or middle click.
- **Magic Utilities** hides the keyboard's battery level. Uninstall it to see the level here.
- **Shortcuts not working in administrator windows?** Turn on **Also work in admin windows** in the General settings.

What has been tested, in detail: [Source/docs/status.md](Source/docs/status.md).

## Problems and ideas

Please [open an issue here](https://github.com/Chavda-Mitul/magic-keyboard/issues), not on the original project. The app's **Report a problem** button opens the original project's page, so copy the report from there and paste it here instead.

## Build it yourself

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
cd Source
dotnet test Orchard.slnx
dotnet publish src/Orchard -c Release -r win-x64 -o publish
```

| Folder | What's inside |
| --- | --- |
| `App/` | Install scripts and the keyboard driver. `Orchard.exe` is in the [release](https://github.com/Chavda-Mitul/magic-keyboard/releases). |
| `Source/` | Source code, tests and developer docs |

## Credits and licence

- [Orchard](https://github.com/jiaweing/orchard) by Jia Wei Ng, [MIT licence](LICENSE).
- Trackpad driver: [MagicTrackpad2ForWindows](https://github.com/vitoplantamura/MagicTrackpad2ForWindows) by Vito Plantamura and Bingxing Wang (GPL-2.0). It is downloaded when you install it, not included here.
- Font: [Allo Round](https://allo.joshpuckett.me) by Josh Puckett (SIL Open Font License 1.1).

Not affiliated with Apple Inc. Apple, Magic Keyboard, Magic Trackpad and Magic Mouse are trademarks of Apple Inc.
