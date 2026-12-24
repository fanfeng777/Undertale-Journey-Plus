# Journey Plus v1.0.1

**Free, unofficial mod for UNDERTALE** · Windows 10 / 11 x64 · [中文](README.md)

Backtracking to talk to someone you missed? Pick a faster walking speed or travel to an available save point. Let dialogue advance on its own, or hold a button to speed through familiar lines. You still make every choice.

**Download**　Open **Releases → Journey Plus v1.0.1 → Assets** and download **`JourneyPlus-v1.0.1-Setup.exe`**. The installer runs offline with no extra downloads.

**Install button greyed out?** Close the old installer and open the one marked **v1.0.1** in the lower right. It fixes the button that stayed disabled after the game check. If the mod already works, keep your backup and carry on playing. No reinstall is needed.

[Get started](#get-started) · [Controls](#controls) · [FAQ](#faq) · [Release history](CHANGELOG.md) · [Rights](#rights)

## Get started

1. Save your game and exit UNDERTALE. Open the installer. It checks your Steam libraries automatically.
2. Click **Install Journey Plus v1** when it finds a compatible copy. If needed, right-click UNDERTALE in Steam, choose **Manage → Browse local files**, then use **Browse** in the installer to select `data.win`.
3. Start the game from Steam. Once you can walk, press **F6** or **Menu** to see the controls. Try **F5** to run and press it again to walk.

> Keep `data.win.journeyplus.bak` beside the game. The installer needs it to restore your original file. Save before traveling. Travel does not save the game or heal you.

## Controls

| Action | Keyboard | Xbox layout |
| --- | --- | --- |
| Toggle walk and run | Shift or F5 | LB |
| Show controls or close the menu | F6 | Menu |
| Pick a save point | T or F7 | View |
| Toggle auto dialogue | A or F8 | X |
| Speed up dialogue | Hold F9 or Ctrl | Hold RB |

**Adjust the pace.** Press F6 or Menu, then Z, Enter or gamepad A for settings. Navigate with the arrow keys, D-pad or left stick. Move up or down to select a setting and left or right to change it. Choose **1.5×, 2× or 3×** for running and **2×, 4× or 8×** for fast dialogue. Set a short, medium or long pause before auto-advance. Press X, Backspace or gamepad B to go back.

**Travel.** Move up or down to pick a stop and left or right to change pages. Press Z, Enter or gamepad A to preview your destination. Confirm again to travel. Story events, chases and area boundaries can limit your options.

**Key conflicts.** Ctrl also opens the game's menu. Press it after dialogue starts, or use F9. The alternate bindings use R, G, V and Q for running, travel, auto and fast dialogue. F5 through F9 stay active. Tab switches between controls and settings.

## FAQ

**Will it work with my translation?**

The installer checks for compatible Windows 1.08 game files. Tests covered one Chinese translation and a normalized English-layout sample. Other builds, translations or mods may differ. Keep your files and backups if the check fails. The in-game menu supports Chinese with a compatible font layout and English otherwise. No translation is included.

**Why are some destinations missing?**

The original save has no full visit history. Journey Plus infers some main-route stops when you load at a save point and remembers new eligible stops during the current session. Restarting resets the settings and rebuilds the list. Some special locations are excluded.

**Why do I sometimes need to advance manually?**

Auto and fast dialogue work with ordinary overworld text. Battles, choices, game menus and some scripted scenes still need your input. The mod menu does not pause the game. Controller layouts may vary.

**Already using an earlier release?**

If you used the v0.3.0 installer, you can keep playing. The gameplay is unchanged. With the matching backup, v1 can also restore that installation. To migrate from a manual installation, first restore your own pre-mod backup.

**How do I uninstall?**

Exit the game, run `JourneyPlus-v1.0.1-Setup.exe` and choose **Uninstall and restore**. Confirm to restore the verified backup. If the files do not match, keep both to avoid losing other changes.

## Downloads and privacy

Get the unsigned installer from the latest release in this repository. Compare its SHA-256 with the release notes or `SHA256SUMS.txt`. The source archives are for developers.

The installer checks local Steam libraries, whether the game is running, the game file and its backup. It does not access saves, collect account or device identifiers, or send telemetry. When reporting an issue, give the version and steps to reproduce it. Keep game files, saves, backups, logs and personal paths private.

## Rights

This independent community project is unaffiliated with the game, translation, platform or tool creators. UNDERTALE and its assets belong to Toby Fox and their respective rights holders. Translations, GameMaker and third-party tools remain under their own terms.

The [UNDERTALE Steam EULA](https://store.steampowered.com/eula/391540_eula_0) restricts modification, decompilation and redistribution. This project grants no rights over the game. Use only where authorized or otherwise permitted by applicable law. Do not redistribute generated game files or extracted code.

Original contributions use [MIT + NO CLAUDE (MITNC-1.0)](LICENSE), which includes additional exclusions. See the [license project](https://github.com/the-shop/mitnc) and [maintainer guide](installer/README.md).
