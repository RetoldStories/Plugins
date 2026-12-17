# Plugins

BepInEx plugins for Code Geass: Lost Stories (ロススト), made by the Retold
Stories project. Each feature is a plugin of its own, with its own settings, so
only the features needed are installed, and a fault in one cannot take the
others down. All plugins built here are released together, with one version.

| Plugin | What it does | Status |
| --- | --- | --- |
| **CglsRedirect** (`src/CglsRedirect`) | Sends the game to a replacement server instead of the official one, and forwards the game's log there | 0.4.0, works in the game (2026-12-17) |
| **CodeGeassStorage** (`vendor/CodeGeassStorage`, by moruma) | Lets the game use copies of its data folders, for example a copy from before an update | 0.1.0, included precompiled with the author's permission; works in the game with CglsRedirect (2026-12-17) |

The project's website, <https://retoldstories.github.io/>, has the installation
guide, how to contribute and how to report a problem.

## Install

All steps take place in the game folder, the folder that holds `ロススト.exe`,
with the game closed. Before installing anything, back up the game as described
on the
[website](https://retoldstories.github.io/install.html#back-up-the-game-now).

### 1. BepInEx

The plugins run on [BepInEx](https://github.com/BepInEx/BepInEx) 5, the
x64 version for Windows. BepInEx 6 does not load them.

1. Download `BepInEx_win_x64_5.4.23.6.zip` from the
   [BepInEx 5.4.23.6 release](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)
   (SHA-256
   `6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755`).
2. Unpack it into the game folder, so that `winhttp.dll`,
   `doorstop_config.ini` and the folder `BepInEx` lie next to `ロススト.exe`.

### 2. Complete core libraries

The game ships stripped versions of the .NET core libraries (`mscorlib.dll`
and others), which lack functions that BepInEx needs. Without complete
versions, BepInEx does not start. They must be the Windows variant of the
game's Unity version, 2021.3.45.

1. Install the Unity Editor 2021.3.45f2 for Windows, through Unity Hub or
   from the [Unity download archive](https://unity.com/releases/editor/archive).

2. Create the folder `corelib` in the game folder and copy into it the DLLs
   from the Editor's folder
   `Editor\Data\MonoBleedingEdge\lib\mono\unityjit-win32\`. At least
   `mscorlib.dll`, `System.dll` and `System.Core.dll` are needed.

3. In `doorstop_config.ini`, section `[UnityMono]`, set:

   ```ini
   dll_search_path_override = corelib
   ```

The corlib archive on unity.bepinex.dev does not work for this game: for
Unity 2021.3.45 it holds the macOS variant (`unityjit-macos`), and the game
stays on a black screen without a BepInEx log
(`DllNotFoundException: System.Native`, see
[BepInEx/UnityDataMiner#3](https://github.com/BepInEx/UnityDataMiner/issues/3)).

### 3. CglsRedirect

1. Download `CglsRedirect.dll` from the
   [latest release](https://github.com/RetoldStories/Plugins/releases/latest)
   and copy it to `BepInEx\plugins\CglsRedirect\CglsRedirect.dll`.
2. Start the game once and close it again. BepInEx then writes the settings
   file `BepInEx\config\cgls.redirect.cfg`.
3. Adjust the settings:

| Section | Key | Default | Meaning |
| --- | --- | --- | --- |
| `[Server]` | `Url` | `https://127.0.0.1` | Address of the replacement server, with `https://` and an optional port, such as `https://127.0.0.1:8443`. No path, query or user name. |
| `[Log]` | `Forward` | `true` | Forwards the game's log to the server while the game runs. |
| `[Log]` | `Level` | `Info` | Lowest level forwarded: `Debug`, `Info`, `Message`, `Warning`, `Error` or `Fatal`, from least to most severe. |

The game connects over https, so the server's certificate must be trusted on
the PC; the server's installation guide covers this. If `Url` is not a valid
address, the plugin closes the game, so that it never reaches the official
server.

### 4. CodeGeassStorage (optional)

The storage relocator lets the game use copies of its data folders instead of
the originals. Details are in [its README](vendor/CodeGeassStorage/README.md).

1. Copy the folder `vendor\CodeGeassStorage\BepInEx` from the release into the
   game folder, merging it with the existing `BepInEx` folder.
2. Copy the two data folders, `%USERPROFILE%\AppData\LocalLow\dmm\ロススト` and
   `%USERPROFILE%\AppData\LocalLow\Unity\dmm_ロススト`, to another place, keeping
   the `LocalLow\...` structure below a common folder.
3. Adjust the settings in `BepInEx\config\CodeGeassStorage.ini`:

| Section | Key | Default | Meaning |
| --- | --- | --- | --- |
| `[Storage]` | `Enabled` | `false` | Set to `true` once the copies are in place. |
| `[Storage]` | `AppDataRoot` | empty | The folder that holds the copied `LocalLow`, not `LocalLow` itself, for example `H:\LostStoriesStorage\AppData`. |
| `[Storage]` | `PersistentDataPath` | empty | Optional absolute path to the copy of `LocalLow\dmm\ロススト`; empty uses `AppDataRoot`. |
| `[Storage]` | `RawDataPath` | empty | Optional absolute path to the copy of its `raw_data` folder; empty uses `AppDataRoot`. |
| `[Storage]` | `UnityCachePath` | empty | Optional absolute path to the copy of `LocalLow\Unity\dmm_ロススト`; empty uses `AppDataRoot`. |

The plugin refuses to run on the original folders and closes the game on any
configuration error. Paths in the file are written without quotation marks.

Not everything moves to the copies (tested 2026-12-17): the game still writes
`asset-bundle\asset-bundle-hash.csv` and the bundle cache's `__info` in the
original folders, and Unity itself writes `Player.log`, its analytics and the
crash reporter settings there. In that test, the contents of the hash list
did not change.

### 5. Check the installation

Start the game. `BepInEx\LogOutput.log` lists every loaded plugin. CglsRedirect
logs a line with the server and CDN host it applied, and the log address if
forwarding is enabled.

### Uninstall

- To switch BepInEx off, set `enabled = false` in `doorstop_config.ini`, or
  delete `winhttp.dll`.
- To remove everything, also delete the folders `BepInEx` and `corelib` and
  the files `doorstop_config.ini`, `.doorstop_version` and `changelog.txt`.
  The game's own files are never changed.

## Build

Required tools:

- the [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0), 10.0.100
  or newer (`global.json`);
- [CSharpier](https://csharpier.com/) 1.4.3, the code formatter, a local tool
  pinned in `dotnet-tools.json`: `dotnet tool restore` installs it. It reads
  its settings (line width 80, indent 2) from `.editorconfig` and skips
  `vendor/` (`.csharpierignore`).

The build also needs a copy of the game's `ロススト_Data\Managed` folder. The
game's files are never part of this repository: the build looks for them in
`..\data\research\game\managed\` (the project's data folder next to this
repository), or wherever `-p:GameManaged=<folder>\` points.

```powershell
dotnet tool restore
dotnet csharpier format .
dotnet build -c Release
dotnet test -c Release
dotnet format style --verify-no-changes
dotnet format analyzers --verify-no-changes
```

The plugins are then in `artifacts\bin\<name>\release\<name>.dll`. GitHub's CI
only checks the formatting (`dotnet csharpier check .`), since it has no game
files to build with.

## Licence

MIT, see [LICENSE](LICENSE). The files in `vendor/` are third-party files and
not covered by it: each folder there names its author.
