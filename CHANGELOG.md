# Journey Plus

## v1.0.1 · 安装器修复 / Windows installer fix

- 修复检测结束后主按钮无法点击的问题。现在可以正常选择文件、重试、安装或卸载并还原。
- 下载 `JourneyPlus-v1.0.1-Setup.exe`，右下角显示 v1.0.1。游戏功能和备份格式保持不变，已安装的玩家无需重装。
- Fixed the primary button staying disabled after the game check. Locate, Retry, Install and Uninstall now work again. The lower right corner shows v1.0.1.
- Gameplay and backup format are unchanged. Existing installations need no update.

## v1 · 第一版 / First edition

- 在自由行动时按 F6 或手柄 Menu 查看按键，切换快走、返回可用的存档点，或让普通对话自动翻页。按住 F9 或 RB 可以临时快放对话。
- Windows 安装器统一为 `JourneyPlus-v1-Setup.exe`。原有 v0.3.0 安装无需重装，保留配套备份即可使用 v1 还原。
- Press F6 or Menu while exploring to see the controls. Toggle run, travel to a save point, let dialogue advance automatically or hold F9 or RB to speed through text.
- The installer and player guides now use v1. Gameplay is unchanged from v0.3.0. No reinstall is needed. Keep the matching backup for verified restore.

## v0.3.0 · Offline Windows installer

- One Windows x64 executable with Steam library detection, file selection and drag-and-drop.
- Local compatibility checks, automatic backup, verified restore and refusal to overwrite a mismatched installation.
- English and Simplified Chinese installer UI. Gameplay matches the v0.2.0 public release.
- 玩家下载 JourneyPlus-Setup.exe 即可，无需另外下载构建工具。安装时自动备份，卸载时校验还原。

## v0.2.0 · Windows preview

- Added an in-game guide matching each action with its keyboard and Xbox-style controls.
- Added LB for run, View for travel, Menu for the guide, X for auto text and RB for fast text. The mod menu reads A and B directly for confirm and back.
- Added a local builder for compatible game files, with separate input and output, repeat-patch checks and a Windows file chooser.
- Use English when the supported Chinese font layout is absent.

## v0.1 · Prototype

- Added configurable walking speed, checkpoint travel, automatic page advance and fast dialogue.
