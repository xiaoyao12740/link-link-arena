# Release Checklist / 发布检查清单

## Play Test / 试玩

- Finish at least one round on Easy, Normal, and Hard.
- Test solo mode and AI competition mode.
- Test no-AI, one-AI, and all-AI configurations.
- Test hint, shuffle, auto-solve, start, pause, restart, settings, history, and exit confirmation.
- Test live spectating after the player finishes before AI opponents.
- Test replay after all participants finish.
- Test sound on/off, volume levels, and missing-sound fallback behavior.

## Windows x64

- Build target: `PC, Mac & Linux Standalone`
- Target platform: Windows
- Architecture: x86_64
- Confirm windowed mode, fullscreen mode, frame-rate settings, and resolution settings.
- Release ZIP must not include `*_BurstDebugInformation_DoNotShip`.

## Android

- Build target: Android
- Scripting backend: IL2CPP
- Target architecture: ARM64
- Orientation: landscape
- Test on a real device if possible:
  - landscape launch
  - touch selection
  - Android back key / system back gesture
  - compact settings UI
  - sound settings

## Open Source

- Keep source repository limited to:
  - `Assets`
  - `Packages`
  - `ProjectSettings`
  - documentation and license files
- Do not commit:
  - `Library`
  - `Temp`
  - `Logs`
  - `obj`
  - `UserSettings`
  - local build output
  - IDE cache folders
  - `*_BurstDebugInformation_DoNotShip`
- Confirm `LICENSE` is present.
- Confirm `THIRD_PARTY_NOTICES.md` records Kenney CC0 sound effects.

## Suggested Release Assets

- `Link-Link-Arena-Windows-x64.zip`
- `Link-Link-Arena-Android-APK.zip`
- `SHA256SUMS.txt`
