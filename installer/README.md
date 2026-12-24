# Building the offline installer

Players can download **JourneyPlus-v1.0.1-Setup.exe** from the v1.0.1 release. These steps are for maintainers. Only use authorized game copies and keep all intermediate files outside the source tree. The project license does not convey rights to the game.

## Reference builds

Use Windows x64 with Node.js 22+, Windows PowerShell 5.1 or later, the .NET Framework 4.x C# compiler and [UndertaleModCli 0.9.2.0](https://github.com/UnderminersTeam/UndertaleModTool/releases/tag/0.9.2.0). Only maintainers need these development tools.

Use the unmodified supported external-font layout as the Chinese input. To reproduce the normalized test fixture, run `node tools/normalize.cjs <ChineseInput> <NewFixturePath>` with a **new** output path. This fixture exercises the canonical layout. It is not independent evidence for every retail game version.

Build both reference outputs using `node build.cjs <Input> <UndertaleModCli.exe> <NewOutputFolder>`. Check that the game inputs are unchanged. Keep the paths private. Run from the repository root, substituting your own paths for the variables below.

```powershell
.\installer\Package.ps1 -English $fixture -EnglishMod $builtEN -Chinese $localized -ChineseMod $builtCN -Output $newPackageFolder
.\installer\Test.ps1 -Setup $exe -Original $fixture -Expected $builtEN -NewFolder $newTestEN
.\installer\Test.ps1 -Setup $exe -Original $localized -Expected $builtCN -NewFolder $newTestCN
```

Use the generated EXE for $exe. Supply full data file paths for the four game inputs. Test directories must not already exist. Tests intentionally retain private test copies including a damaged test backup. Never publish those directories.

The tests also compile a separate WinForms test program in each private test directory. It checks the primary button during and after background work, invokes the install handler on a marked test copy, and verifies the backup and output. It also checks rescan, retry and restore availability. The test program is never included in the installer.

## What ships

The installer embeds the project license, an original icon and a compact offline recipe. The recipe records the mod's instruction insertions in six events, variable and function metadata, pointer locations, change masks and new strings. The packager checks that added strings come from this project. It does not include the original game file, assets, extra translation files or a copy of the compiler.

The runtime checks the game layout and hashes of the original code and string areas. It operates locally, relocates pointers and checks the modified areas. It preserves local sound, image, and font data. Changes to the gameplay scripts or compiler can invalidate the insertion boundaries. Re-evaluate those boundaries and run both byte-for-byte comparisons for every release.

The installer uses the Windows .NET Framework and runs with the current user's permissions. Keep only the EXE, a SHA-256 checksum and the public sources in releases. No signing key, personal account information, crash reports or install logs belong in the repository.

## Local automation

The UI accepts a data.win file dropped onto the executable. For automated tests, pass `--check`, `--install` or `--uninstall` followed by the file path. Check returns 0 for a compatible input and 1 for a verified installation. Install and uninstall return 0 on success. Other return codes indicate a blocked operation or error. Installation uses a same-directory temporary file and an atomic replacement with backup. Uninstall verifies the current file against a reconstruction from the backup before restoring it.
