# Lost Stories Storage Relocator (by moruma)

A BepInEx plugin by **moruma**, included here with the author's permission
(2026-12-13) as the precompiled files the author published. It was not built in
this repository, and its source is not part of it. The MIT licence of this
repository does not cover these files; they remain the author's.

**What it does:** the game keeps its data in two folders, `LocalLow\dmm\ロススト`
(its downloads, with `raw_data`) and `LocalLow\Unity\dmm_ロススト` (Unity's
bundle cache). With the plugin, the game uses copies of these folders somewhere
else instead, for example a copy from before an update, or one on another
drive. It refuses to run on the original folders and has no network code.

## Files

| File | Version | SHA-256 |
| --- | --- | --- |
| `BepInEx/plugins/CodeGeassStorage/CodeGeassStorage.dll` | 0.1.0 | `de41e4ce52d90bd9843309e02c4358cb402a0cb333d3b86459d8ad2b05ae1fb3` |
| `BepInEx/patchers/CodeGeassStorage.Boot.dll` | 0.1.0 | `703f567290bfc4f4378ac5b13051291ef2e493cc01b6b302519a331462a3f86c` |
| `BepInEx/config/CodeGeassStorage.ini` | 0.1.0 | `296cbbb32a324fdfb08e84b6e01d5a7d43a494396cf8acbbda7d48a1db4877de` |

The files are kept byte for byte as published (`.gitattributes` turns off line
ending changes for this folder).

## Install

Copy the `BepInEx` folder into the game folder, next to `ロススト.exe`. Copy the
two data folders, then, with the game closed, set `AppDataRoot` (the folder
that holds the copied `LocalLow`) and `Enabled = true` in
`BepInEx\config\CodeGeassStorage.ini`. The file explains each setting.

The plugin needs BepInEx with the complete core libraries, set up as in the
[repository README](../../README.md#2-complete-core-libraries).
