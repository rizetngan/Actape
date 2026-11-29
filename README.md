<div align="center">

<img src="docs/actape-icon.png" width="112" alt="Actape 图标">

# Actape

**随录随用的轻量化鼠标与键盘宏工具**

[![macOS CI](https://github.com/rizetngan/Actape/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/rizetngan/Actape/actions/workflows/build.yml) [![Windows CI](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml/badge.svg?branch=main)](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml) ![macOS license: MIT](https://img.shields.io/badge/macOS-MIT-blue) ![Windows license: MPL-2.0](https://img.shields.io/badge/Windows-MPL--2.0-blue) ![Release](https://img.shields.io/github/v/release/rizetngan/Actape?label=release)

简体中文 · [English](README.en.md)

[功能](#功能) · [macOS](#macos) · [Windows](#windows) · [下载安装](#下载安装) · [开发](#开发)

</div>

<p align="center">
<img src="docs/actape-workflow.svg" width="100%" alt="Actape 鼠标与键盘宏：录制、编辑、绑定触发键、执行回放">
</p>

<p align="center">
<img src="docs/windows-preview.png" width="94%" alt="Actape Windows v1.1.0 原生界面，展示宏列表、录制、触发方式和步骤编辑区域">
<br><sub>Windows v1.1.0 实际界面预览 · 当前截图展示宏管理与录制入口</sub>
</p>

Actape 是一款面向 macOS 与 Windows 的原生宏工具。把重复的鼠标与键盘操作录下来、编辑步骤，再用鼠标侧键、键盘单键或快捷键组合随时触发。**一个轻量 App 完成录制、编辑、触发和回放，不需要额外安装鼠标映射软件。**

## 功能

[鼠标侧键触发说明](docs/MOUSE_BUTTON_TRIGGER.md) · [键盘与操作步骤编辑说明](docs/KEY_ACTION_EDITOR.md)

- **随手录制**：系统级捕获鼠标点击、拖动、滚动和键盘操作。
- **操作录入**：新增步骤只需选择「录入操作 / 输入文字 / 等待」；同时保留精细的步骤编辑。
- **统一触发键**：直接按下鼠标侧键、键盘单键或快捷键组合完成绑定。
- **灵活回放**：每个宏独立配置单击触发或按住循环，支持执行次数与速度设置。
- **宏管理**：新建、复制、删除、自动保存，支持 JSON 导入与导出。
- **全局快捷键**：通过 F6 / F7 快速开始录制与测试执行。

## macOS

**状态：** macOS 已通过编译与用户实机验收

原生 SwiftUI 实现，使用 CoreGraphics 监听和回放系统级输入事件。

- 录制鼠标点击、拖动、滚动及键盘输入。
- 编辑步骤、设置循环次数与回放速度。
- 鼠标侧键、键盘单键、组合快捷键均可触发宏，支持单击与按住循环。
- 全局 F6 / F7 快捷键，可在设置中调整。
- JSON 导入导出与自动保存。

录制后可通过「录入操作 / 输入文字 / 等待」补充步骤；旧宏数据仍可直接读取。

## Windows

**状态：** Windows 正式版 v1.1.0

原生 WPF 实现，使用 Win32 低级鼠标/键盘钩子与 `SendInput`，与 macOS 版本独立实现，不依赖额外驱动映射程序。

- 鼠标点击、拖动、滚动录制；可选录制键盘操作。
- 编辑坐标、延迟、点击次数、按键和文字输入步骤。
- 直接绑定标准鼠标侧键 XBUTTON1 / XBUTTON2、键盘单键或组合键。
- 每个宏独立选择单击触发，或按住循环、松开停止。
- 系统托盘常驻、自动保存、JSON 导入导出。

Windows 版已完成编译、独立 EXE 启动、界面检查及用户实机验收。

## 下载安装

**Actape v1.2.1 已正式发布。** 下载安装包请前往 [GitHub Releases](https://github.com/rizetngan/Actape/releases/tag/v1.2.1)。

- [macOS 构建与发布记录](https://github.com/rizetngan/Actape/actions/workflows/build.yml)
- [Windows 构建产物](https://github.com/rizetngan/Actape/actions/workflows/windows-build.yml)
- [全部 Releases](https://github.com/rizetngan/Actape/releases)

正式版提供 macOS Universal 与 Windows x64 安装包。下载后可使用 Release 中的 `SHA256SUMS.txt` 校验文件完整性。

## 命令行安装

直接复制下方对应系统的命令。脚本会获取**最新稳定 Release**、校验 SHA-256，并保留已有宏数据，无需安装 Git 或开发工具。

### macOS · 终端

```bash
curl --http1.1 -fL --connect-timeout 12 --max-time 45 \
  https://raw.githubusercontent.com/rizetngan/Actape/main/scripts/install-macos.sh \
  -o /tmp/actape-install.sh && bash /tmp/actape-install.sh
```

应用优先安装到 `/Applications`，没有写入权限时使用 `~/Applications`。如果已有系统级安装但无法直接升级，脚本会停止并提示手动处理；首次启动的输入控制权限仍需在 macOS 中授予。

### Windows · PowerShell

```powershell
$ErrorActionPreference = 'Stop'
$script = Join-Path $env:TEMP 'install-actape.ps1'
Invoke-WebRequest -UseBasicParsing 'https://raw.githubusercontent.com/rizetngan/Actape/main/scripts/install-windows.ps1' -OutFile $script
& $script
```

默认安装到 `%LOCALAPPDATA%\Programs\Actape`，并启动 `Actape.exe`；宏数据保留在原来的 `%APPDATA%\Actape` 目录。已有程序在运行时会提示先退出，不会直接终止它。

安装脚本源码：[macOS](scripts/install-macos.sh) · [Windows](scripts/install-windows.ps1)。仅想检查最新安装包及校验结果、不实际安装时，可在命令末尾添加 `--download-only`（macOS）或 `-DownloadOnly`（Windows）。

## 使用 Agent 安装

将以下整段指令复制给能够操作本机的 Agent（例如 ChatGPT Work、Codex 或 Claude Code），即可让其按当前系统完成安装：

```text
请帮我在这台电脑安装 Actape 最新稳定正式版：
https://github.com/rizetngan/Actape

1. 检查当前系统与 CPU 架构，仅从上述仓库的 GitHub Releases 获取最新稳定版；macOS 选择 universal ZIP，Windows x64 选择对应 ZIP。不要从第三方网站下载，也不要为安装正式版而编译源码或安装开发工具。
2. 下载该版本的 SHA256SUMS.txt，核对安装包 SHA-256；不一致立即停止。
3. 检查是否已安装 Actape。保留已有宏与配置，必要时备份旧程序。macOS 将解压后的 Actape.app 安装到“应用程序”（权限不足时可放到用户 Applications）；Windows 将 Actape.exe 及随附文件放入用户程序目录，并按需创建快捷方式。
4. 安装完成后启动验证。macOS 如需“设备控制和数据访问”或“辅助功能”权限，请打开对应设置，由我自行授权；不要绕过系统安全校验。涉及覆盖旧程序或需要管理员授权时，先说明再由我确认。
5. 告诉我安装版本、安装路径、SHA-256 校验结果、启动状态，以及需要我完成的权限步骤。不要删除我的宏数据或修改其他应用。
```

## 使用方法

### macOS

1. 从 [Releases](https://github.com/rizetngan/Actape/releases/tag/v1.2.1) 下载 macOS ZIP，解压后将 Actape.app 放入「应用程序」文件夹。
2. 首次启动后，在「系统设置 → 隐私与安全性」中为 Actape 授予「设备控制和数据访问」或旧版系统中的「辅助功能」权限。
3. 点击录制，完成操作后停止录制；编辑步骤并测试执行。
4. 在宏详情中点击触发键，直接按鼠标侧键、键盘单键或组合键完成绑定。

### Windows

1. 启动 `Actape.exe`。
2. 新建宏，点击「开始录制」，在倒计时结束后执行要录制的操作。
3. 按 F6 或点击「完成录制」，编辑步骤并点击「测试执行」。
4. 点击「设置触发键…」，按下鼠标侧键、键盘单键或组合键。
5. 为该宏选择单击或按住模式；关闭主窗口后应用会留在系统托盘。

## 开发

### macOS

要求 Xcode 26.4+ 与 macOS 26.4+。

```bash
xcodebuild -project Actape.xcodeproj -scheme Actape \
  -configuration Debug -destination 'platform=macOS' \
  CODE_SIGNING_ALLOWED=NO build
```

### Windows

要求 Windows 10/11 与 .NET 10 SDK。

```powershell
dotnet build Windows/Actape.Windows/Actape.Windows.csproj -c Release

dotnet publish Windows/Actape.Windows/Actape.Windows.csproj -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true
```

GitHub Actions 分别负责 macOS Universal 和 Windows x64 正式版本构建与发布。

## 数据与兼容

- macOS 数据：`~/Library/Application Support/Actape/macros.json`
- Windows 数据：`%APPDATA%\Actape\Windows\macros.json`
- 从旧版 Macrobot 升级时，首次启动会将原有宏文件复制到 Actape 的新目录，旧文件保留不删除。
- 两个平台目前使用各自的数据模型；可通过 JSON 导入导出迁移兼容的宏数据。

macOS 更换了独立 Bundle Identifier，升级后首次使用需要重新授予系统输入权限。

部分鼠标厂商会将侧键转换为键盘事件，或不向系统发送标准 XBUTTON 事件；此类设备需要按具体型号验证。Windows 普通权限进程也无法可靠向管理员权限窗口注入输入。

## 致谢与许可

macOS 原始实现基于 [illixion/MacroBot](https://github.com/illixion/MacroBot)（MIT）继续开发，保留上游版权与根目录 [MIT License](LICENSE)。Windows 版本为独立原生实现，源代码及 Windows 安装脚本采用 [MPL-2.0](Windows/Actape.Windows/LICENSE)，由 Rizet Ngan 维护。原创文档文字与说明性图示采用 [CC BY 4.0](CONTENT-LICENSE)，截图、图标和品牌素材不在该授权范围内，详见 [ASSET-RIGHTS.md](ASSET-RIGHTS.md)。v1.1.0 及此前发布版本仍按原 MIT 条款授权。

[macOS MIT License](LICENSE) · [Windows MPL-2.0](Windows/Actape.Windows/LICENSE) · [问题反馈](https://github.com/rizetngan/Actape/issues)


## Updates

Actape checks stable releases every six hours. Use Check for Updates from the Windows tray or macOS application menu. Confirm the update to download and verify the published package, preserve macros, and restart. macOS installations outside the standard Applications folders use the release page instead. The current ad-hoc signing model can require renewed system permissions; Sparkle and Developer ID signing remain a future enhancement.

> **?????? v1.2.1**???????? 6 ??????????????????????
