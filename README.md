# Plugins

BepInEx plugins for Code Geass: Lost Stories (ロススト), made by the Retold
Stories project. Each feature is a plugin of its own, with its own settings, so
only the features needed are installed, and a fault in one cannot take the
others down. All plugins built here are released together, with one version.

| Plugin | What it does | Status |
| --- | --- | --- |
| **CglsRedirect** (`src/CglsRedirect`) | Sends the game to a replacement server instead of the official one, and forwards the game's log there | 0.4.0, not yet tried in the game |
| **CodeGeassStorage** (`vendor/CodeGeassStorage`, by moruma) | Lets the game use copies of its data folders, for example a copy from before an update | 0.1.0, included precompiled with the author's permission |

The project's website, https://retoldstories.github.io/, has the installation
guide, how to contribute and how to report a problem.

## Install

The plugins need [BepInEx 5](https://github.com/BepInEx/BepInEx) in the game
folder, with complete core libraries: the game ships stripped ones that BepInEx
cannot run with.

- **CglsRedirect:** copy `CglsRedirect.dll` to `BepInEx\plugins\CglsRedirect\`.
  Start the game once: BepInEx writes the settings to
  `BepInEx\config\cgls.redirect.cfg`. Set `Url` in `[Server]` to the server's
  address, for example `https://127.0.0.1`. If the address is not valid, the
  plugin closes the game rather than letting it reach the official server.
- **CodeGeassStorage:** see [its README](vendor/CodeGeassStorage/README.md).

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
