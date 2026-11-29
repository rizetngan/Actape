<div align="center">

<img src="docs/actape-icon.png" width="112" alt="Actape icon">

# Actape

**A lightweight, ready-when-you-need-it mouse and keyboard macro tool.**

[![macOS CI](https://github.com/rizetngan/Actape/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/rizetngan/Actape/actions/workflows/build.yml) [![Windows CI](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml/badge.svg?branch=main)](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml) ![macOS license: MIT](https://img.shields.io/badge/macOS-MIT-blue) ![Windows license: MPL-2.0](https://img.shields.io/badge/Windows-MPL--2.0-blue) ![Release](https://img.shields.io/github/v/release/rizetngan/Actape?label=release)

[简体中文](README.md) · English

[Features](#features) · [macOS](#macos) · [Windows](#windows) · [Download](#download) · [Development](#development)

</div>

<p align="center">
<img src="docs/actape-workflow.svg" width="100%" alt="Actape mouse and keyboard macro workflow: record, edit, bind a trigger and replay">
</p>

<p align="center">
<img src="docs/windows-preview.png" width="94%" alt="Actape Windows v1.1.0 native interface showing macro list, recording, trigger mode and step editor">
<br><sub>Actual Windows v1.1.0 interface preview · Macro management and recording entry point</sub>
</p>

Actape is a native macro utility for macOS and Windows. Record repetitive mouse and keyboard actions, edit them as steps, assign a mouse side button, single keyboard key, or shortcut chord to trigger playback. **One lightweight app for recording, editing, triggering, and playback—without a separate mouse-remapping utility.**

## Features

[Mouse-button trigger guide](docs/MOUSE_BUTTON_TRIGGER.md) · [Keyboard and action-step editor guide](docs/KEY_ACTION_EDITOR.md)

- **Quick recording:** Capture system-wide mouse clicks, drags, scrolling, and keyboard input.
- **Quick step entry:** Add an action by recording it, entering text, or adding a wait; edit any step afterwards.
- **Unified triggers:** Bind a macro by pressing a mouse side button, keyboard key, or shortcut combination.
- **Flexible playback:** Configure each macro for tap-to-trigger or hold-to-repeat; adjust repeat count and speed.
- **Macro management:** Create, duplicate, delete, auto-save, and import/export JSON.
- **Global shortcuts:** Use F6 / F7 to start recording and test playback.

## macOS

**Status:** macOS build and hands-on testing passed

A native SwiftUI implementation using CoreGraphics to monitor and replay system input events.

- Record mouse clicks, drags, scrolling, and keyboard input.
- Edit steps and configure repeat count and playback speed.
- Bind a side button, single keyboard key, or shortcut chord; choose tap or hold-to-repeat.
- Configurable global F6 / F7 shortcuts.
- JSON import/export and automatic persistence.

Add individual actions through Record Action / Type Text / Wait. Existing macro files remain compatible.

## Windows

**Status:** Windows v1.1.0 released

A native WPF implementation using Win32 low-level mouse/keyboard hooks and `SendInput`. It is implemented independently from the macOS app and does not require a separate remapping driver.

- Record mouse clicks, drags, and scrolling; keyboard recording is optional.
- Edit coordinates, delays, click counts, keys, and text-input steps.
- Bind mouse side buttons XBUTTON1 / XBUTTON2, single keyboard keys, or shortcut chords.
- Configure each macro for tap-to-trigger or hold-to-repeat, stopping on release.
- System-tray operation, automatic persistence, and JSON import/export.

Windows builds, launches, and user hands-on testing have passed.

## Download

**Actape v1.2.0 is officially released.** Download installers from [GitHub Releases](https://github.com/rizetngan/Actape/releases/tag/v1.2.0).

- [macOS build and release workflow](https://github.com/rizetngan/Actape/actions/workflows/build.yml)
- [Windows build artifacts](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml)
- [All releases](https://github.com/rizetngan/Actape/releases)

The official release provides macOS Universal and Windows x64 packages, plus `SHA256SUMS.txt` to verify their integrity.

## Command-line installation

These commands download the **latest stable GitHub Release**, verify its SHA-256 checksum, and preserve existing macros. No build tools are required.

### macOS · Terminal

```bash
curl --http1.1 -fL --connect-timeout 12 --max-time 45 \
  https://raw.githubusercontent.com/rizetngan/Actape/main/scripts/install-macos.sh \
  -o /tmp/actape-install.sh && bash /tmp/actape-install.sh
```

Installs to `/Applications` where writable, otherwise `~/Applications`. macOS may still require input or Accessibility permission approval.

### Windows · PowerShell

```powershell
$ErrorActionPreference = 'Stop'
$script = Join-Path $env:TEMP 'install-actape.ps1'
Invoke-WebRequest -UseBasicParsing 'https://raw.githubusercontent.com/rizetngan/Actape/main/scripts/install-windows.ps1' -OutFile $script
& $script
```

Installs to `%LOCALAPPDATA%\Programs\Actape` and preserves macros in `%APPDATA%\Actape`. Quit any running Actape instance before upgrading.

Source scripts: [macOS](scripts/install-macos.sh) · [Windows](scripts/install-windows.ps1). For verification without installing, use `--download-only` on macOS or `-DownloadOnly` on Windows.

## Install with an AI Agent

Copy this prompt into an Agent that can operate your computer:

```text
Install the latest stable version of Actape on this computer:
https://github.com/rizetngan/Actape

1. Detect the operating system and CPU architecture. Use only this repository's official GitHub Releases (macOS universal ZIP or Windows x64 ZIP). Do not use third-party mirrors or build from source.
2. Verify the package against the SHA256SUMS.txt file from the same release. Stop if the checksum does not match.
3. Check for an existing installation and preserve all saved macros and settings. Install Actape.app to Applications on macOS, or Actape.exe and its bundled files to a user-owned directory on Windows.
4. Launch Actape and verify it opens. Let me approve any macOS input/Accessibility permissions and ask before replacing an installed app or requesting administrator access; never bypass system security.
5. Report the installed version, location, checksum verification, launch result, and remaining manual steps.
```

## Usage

### macOS

1. Download the macOS ZIP from [Releases](https://github.com/rizetngan/Actape/releases/tag/v1.2.0), unzip it, and move Actape.app to Applications.
2. On first launch, grant Actape the required input permission in System Settings → Privacy & Security → Device Control and Data Access (or Accessibility on older macOS versions).
3. Start recording, perform the actions, then stop. Edit the steps and test playback.
4. Bind a mouse side button, single key, or shortcut chord in the macro details.

### Windows

1. Launch `Actape.exe`.
2. Create a macro and click Record. Perform the actions after the countdown.
3. Press F6 or click Finish Recording, edit the steps, and click Test.
4. Click Set Trigger Key, then press a side button, single keyboard key, or shortcut chord.
5. Choose tap or hold mode. Closing the main window keeps Actape running in the system tray.

## Development

### macOS

Requires Xcode 26.4+ and macOS 26.4+.

```bash
xcodebuild -project Actape.xcodeproj -scheme Actape \
  -configuration Debug -destination 'platform=macOS' \
  CODE_SIGNING_ALLOWED=NO build
```

### Windows

Requires Windows 10/11 and the .NET 10 SDK.

```powershell
dotnet build Windows/Actape.Windows/Actape.Windows.csproj -c Release

dotnet publish Windows/Actape.Windows/Actape.Windows.csproj -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true
```

GitHub Actions builds and publishes the macOS Universal and Windows x64 release packages.

## Data and compatibility

- macOS data: `~/Library/Application Support/Actape/macros.json`
- Windows data: `%APPDATA%\Actape\Windows\macros.json`
- On first launch after upgrading from Macrobot, Actape copies the existing macro file into its new data directory. The legacy file is kept.
- The platforms currently use separate data models; compatible macro data can be moved through JSON import/export.

The macOS app now uses its own Bundle Identifier. Input permissions must be granted again after upgrading.

Some mouse vendors translate side buttons into keyboard events or do not emit standard XBUTTON events. Such devices require model-specific validation. On Windows, a non-elevated process also cannot reliably inject input into elevated windows.

## Credits and license

The original macOS implementation is based on [illixion/MacroBot](https://github.com/illixion/MacroBot) (MIT); its upstream copyright and root [MIT License](LICENSE) are retained. The independent native Windows implementation and Windows installer are licensed under [MPL-2.0](Windows/Actape.Windows/LICENSE) and maintained by Rizet Ngan. Original documentation text and explanatory diagrams are licensed under [CC BY 4.0](CONTENT-LICENSE); screenshots, icons and brand assets are excluded; see [ASSET-RIGHTS.md](ASSET-RIGHTS.md). The v1.1.0 release and earlier versions retain their original MIT terms.

[macOS MIT License](LICENSE) · [Windows MPL-2.0](Windows/Actape.Windows/LICENSE) · [Report an issue](https://github.com/rizetngan/Actape/issues)

> **Update-enabled v1.2.0**: automatic release checks at startup and every six hours; confirm updates using the platform-specific flow.
