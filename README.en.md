# Journey Plus

Unofficial Windows mod for UNDERTALE · v0.3.0 · [中文](README.md)

Press **F6** or **Menu** during free movement to see controls. Press Z, Enter or gamepad A for settings. Use arrows, the D-pad or the left stick to navigate. Use X, Backspace or gamepad B to return. Tab switches between the guide and settings.

| Action | Keyboard | Xbox layout |
| --- | --- | --- |
| Toggle run | Shift or F5 | LB |
| Show controls | F6 | Menu |
| Travel to a save point | T or F7 | View |
| Toggle auto dialogue | A or F8 | X |
| Fast dialogue | Hold Ctrl or F9 | Hold RB |

Select 1.5×, 2× or 3× walking speed and 2×, 4× or 8× text playback. The alternate letter keys are R, G, V and Q. The function keys remain active. Ctrl also opens the original menu, so press it after dialogue begins.

## Install or remove · Windows 10 / 11 x64

Check the rights notice below. Download **JourneyPlus-Setup.exe** from **Releases → Latest → Assets**. The installer works offline using the Windows .NET Framework. Players need no separate Node.js, CLI, or mod manager. The EXE is unsigned. Verify the SHA-256 published with the release.

1. Save and exit UNDERTALE. Open the EXE. It checks local Steam libraries. If needed, browse for the game’s **data.win** or drag that file onto the installer icon.
2. Click **Install Journey Plus**. When it finishes, launch the game. Press F6 or Menu during free movement.
3. Keep **data.win.journeyplus.bak** private and beside the installed data file. To uninstall, exit the game, reopen the installer, choose **Uninstall and restore**, and confirm. It verifies the pair before restoring the original.

Already using v0.2? The gameplay is unchanged. You can keep that version. To migrate, first restore your own pre-mod backup. Unsupported files, missing or mismatched backups and other modifications are never forcibly overwritten.

The installer uses your local game copy. No game assets, standalone game data, third-party compiler, saves or telemetry are bundled. It reads Steam library locations and checks for a running game. See the [maintainer guide](installer/README.md) to build from source.

## Limits

This preview targets the Windows 1.08 bytecode layout. Build checks covered one localized layout and a normalized English-layout fixture. Other editions, translations, hardware controllers and mod combinations may differ. The Chinese UI requires the supported localized font layout.

The original save format has no complete visit history. The mod infers some main-route stops at a checkpoint and remembers newly reached stops during the current session. Settings reset on restart. Some areas and story events restrict travel. Travel does not heal or save. Save before testing new routes. Menus do not freeze the world.

Auto and fast modes handle regular overworld text. Battles, choices and some scripted sequences require manual input. If reporting a problem, describe the version and steps. Remove personal paths and account details. Never attach game files, full logs or saves.

## Rights

Unofficial community project. UNDERTALE and its assets belong to Toby Fox and their respective rights holders. Third-party tools, translations and GameMaker remain under their own terms. There is no affiliation with or endorsement by the game, tool or platform owners.

The [UNDERTALE Steam EULA](https://store.steampowered.com/eula/391540_eula_0) restricts modification, decompilation and redistribution. This project grants no rights over the game. Use only where authorized or otherwise permitted by applicable law. Do not redistribute generated game files or extracted code.

Original contributions use [MIT + NO CLAUDE (MITNC-1.0)](LICENSE), which includes additional exclusions. See the [license project](https://github.com/the-shop/mitnc).
