# Journey Plus

Unofficial Windows mod for UNDERTALE · v0.2.0 preview · [中文](README.md)

Press **F6** or **Menu** during free movement to see controls. Press Z, Enter or gamepad A for settings. Use arrows, the D-pad or the left stick to navigate. Use X, Backspace or gamepad B to return. Tab switches between the guide and settings.

| Action | Keyboard | Xbox layout |
| --- | --- | --- |
| Toggle run | Shift or F5 | LB |
| Show controls | F6 | Menu |
| Travel to a save point | T or F7 | View |
| Toggle auto dialogue | A or F8 | X |
| Fast dialogue | Hold Ctrl or F9 | Hold RB |

Select 1.5×, 2× or 3× walking speed and 2×, 4× or 8× text playback. The alternate letter keys are R, G, V and Q. The function keys remain active. Ctrl also opens the original menu, so press it after dialogue begins.

## Build and install

Check the rights notice below first. Use your own compatible game copy. Close the game and back up both the original `data.win` and your saves. Restore the pre-mod file before upgrading.

1. Extract the release archive to a writable folder outside the game directory.
2. Install [Node.js](https://nodejs.org/) 22 or newer. Extract the Windows x64 CLI from [UndertaleModTool 0.9.2.0](https://github.com/UnderminersTeam/UndertaleModTool/releases/tag/0.9.2.0) with its dependencies.
3. Run **Build.cmd**. Choose your game's `data.win` and then `UndertaleModCli.exe`. Or run the following command in the extracted folder with your own paths and a new output directory.

```powershell
node .\build.cjs "..\game\data.win" "..\tools\UndertaleModCli.exe" ".\PRIVATE-BUILD"
```

4. Only after a successful build, copy the new `data.win` from the indicated private directory into your game folder. Start the game and check F6 during free movement. To uninstall, close the game and restore your original file.

The builder works on a copy. Keep every build directory private, including failed builds. No game assets, compiled game files, save data or third-party tools are bundled.

## Limits

This preview targets the Windows 1.08 bytecode layout. Build checks covered one localized layout and a normalized English-layout fixture. Other editions, translations, hardware controllers and mod combinations may differ. The Chinese UI requires the supported localized font layout.

The original save format has no complete visit history. The mod infers some main-route stops at a checkpoint and remembers newly reached stops during the current session. Settings reset on restart. Some areas and story events restrict travel. Travel does not heal or save. Save before testing new routes. Menus do not freeze the world.

Auto and fast modes handle regular overworld text. Battles, choices and some scripted sequences require manual input. If reporting a problem, describe the version and steps. Remove personal paths and account details. Never attach game files, full logs or saves.

## Rights

Unofficial community project. UNDERTALE and its assets belong to Toby Fox and their respective rights holders. Third-party tools, translations and GameMaker remain under their own terms. There is no affiliation with or endorsement by the game, tool or platform owners.

The [UNDERTALE Steam EULA](https://store.steampowered.com/eula/391540_eula_0) restricts modification, decompilation and redistribution. This project grants no rights over the game. Use only where authorized or otherwise permitted by applicable law. Do not redistribute generated game files or extracted code.

Original contributions use [MIT + NO CLAUDE (MITNC-1.0)](LICENSE), which includes additional exclusions. See the [license project](https://github.com/the-shop/mitnc).
