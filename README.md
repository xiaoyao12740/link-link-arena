# Link Link Arena / 连连看竞技场

**Link Link Arena** is a Unity-based Link Link puzzle game with solo play, AI competition, live spectating, replay review, history records, keyboard shortcuts, display settings, and sound effects.

**连连看竞技场** 是一个基于 Unity 制作的连连看小游戏，支持单人游玩、AI 对战、实时观战、赛后复盘、历史战绩、快捷键、显示设置和基础音效。

## Features / 功能

- Three difficulties: Easy, Normal, Hard.
- Solo mode and AI competition mode.
- Optional AI opponents: Novice, Skilled, and Master.
- Master AI traits can be configured for speed, scoring, or all-round performance.
- Player tools: hint, shuffle, and auto-solve.
- Live spectator mode after the player finishes while AI opponents are still playing.
- Multi-board replay review after a match ends.
- Real-time board, speed ranking, score ranking, and combined ranking.
- History records grouped by solo/versus and difficulty.
- Configurable frame rate, resolution, fullscreen/windowed mode, and sound volume.
- Windows desktop build and Android landscape build support.

- 三种难度：简单、普通、困难。
- 支持个人模式和 AI 对战模式。
- 可选择 AI 对手：新手、熟练、高手。
- 高手 AI 可配置速度、积分或全能特长。
- 玩家道具：提示、刷新、代打。
- 玩家完成后可观战未完成的 AI。
- 对局结束后支持多人分屏复盘。
- 支持实时榜、时间榜、积分榜、综合榜。
- 历史战绩按个人/对战和难度分类保存。
- 支持帧率、分辨率、全屏/窗口、音效音量设置。
- 支持 Windows 桌面版和 Android 横屏版。

## Project Info / 项目信息

- Unity version: `2022.3.62f3c1`
- Main scene: `Assets/Scenes/SampleScene.unity`
- Main gameplay script: `Assets/LinkLinkGame.cs`
- Android build settings: `Assets/Editor/AndroidBuildSettings.cs`
- Runtime sound effects: `Assets/Resources/Audio/SFX`

## Controls / 操作

Mouse or touch:

- Select two identical tiles to remove them.
- A valid path may turn at most twice.
- Use hint and shuffle when stuck.

Keyboard shortcuts are configurable in the in-game settings. On Android, the system back key closes the top popup first, then opens the exit confirmation dialog.

鼠标或触摸：

- 选择两个相同方块进行消除。
- 连接路径最多允许两次转弯。
- 卡住时可以使用提示或刷新。

快捷键可在游戏内设置中配置。Android 返回键会优先关闭最上层弹窗；没有弹窗时会打开退出确认。

## Build / 构建

Open the project with Unity `2022.3.62f3c1` or a compatible Unity 2022.3 LTS editor.

Menu build shortcuts:

- `Build/Release/Windows x64`
- `Build/Release/Android APK`

Android build settings are applied by `Assets/Editor/AndroidBuildSettings.cs`:

- Landscape orientation
- IL2CPP scripting backend
- ARM64 target architecture

## Release Packages / 发布包

The release build should contain only runtime deliverables:

- Windows x64 ZIP
- Android APK ZIP
- SHA-256 checksum file

Do not include Unity generated folders such as `Library`, `Temp`, `Logs`, `obj`, `UserSettings`, or `*_BurstDebugInformation_DoNotShip`.

## Repository Layout / 仓库结构

```text
Assets/
Packages/
ProjectSettings/
README.md
LICENSE
THIRD_PARTY_NOTICES.md
RELEASE_CHECKLIST.md
```

Unity generated files, local builds, IDE caches, and temporary folders are ignored by `.gitignore`.

## Third-Party Assets / 第三方资源

Sound effects are from **Kenney Interface Sounds**, licensed under CC0.

See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Earlier Prototype / 早期原型

This Unity project evolved from an earlier MATLAB Link Link rules prototype. The MATLAB project is kept as a separate repository and should not be overwritten by this project.

本 Unity 项目由早期 MATLAB 连连看规则原型演进而来。MATLAB 项目应作为独立仓库保留，不应被本项目覆盖。

## Source Availability / 源码公开说明

This repository is public for portfolio review, learning, and non-commercial study. It is **not** released under MIT and does **not** grant commercial-use rights.

本仓库公开用于作品集展示、学习和非商业研究。它**不是 MIT 许可证**，也**不授权商业使用**。

Allowed:

- viewing, studying, and running the project;
- non-commercial forks and personal learning modifications;
- code review, classroom demo, and portfolio reference with attribution.

Not allowed without written permission:

- commercial publishing;
- selling or licensing the game or derivatives;
- uploading modified versions to commercial stores;
- removing attribution and redistributing it as another product.

Commercial licensing, revenue sharing, publishing cooperation, buyout, or acquisition can be negotiated with the repository owner.

如有商业使用、盈利发行、合作发行、买断或收购需求，可以联系仓库所有者另行协商。

See [LICENSE](LICENSE) for details.
