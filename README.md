# BuildInfo

A lightweight Unity utility that automatically captures and stores build metadata at compile time, making it accessible at runtime.

## Overview

BuildInfo hooks into the Unity build pipeline to record snapshot data before every build — including version strings, Git branch/commit, timestamp, platform settings, and more. At runtime, your game or application can load this data from Resources to display or log it anywhere.

## Project Structure

```
Assets/BuildInfo/
├── Editor/
│   ├── BuildInfoUpdater.cs       # IPreprocessBuildWithReport hook — populates data before every build
│   ├── BuildInfoDataEditor.cs    # Custom inspector that makes all fields read-only
│   └── BuildInfo.Editor.asmdef
└── Runtime/
    ├── BuildInfoData.cs          # ScriptableObject data container + Load() helper
    └── BuildInfo.Runtime.asmdef
```

## How It Works

1. A Unity build is initiated.
2. `BuildInfoUpdater.OnPreprocessBuild()` runs automatically (callback order 0).
3. It creates or updates `Assets/BuildInfo/Resources/BuildInfo.asset` with current values:
   - App and Unity versions
   - Android version code / iOS build number
   - Git branch and commit SHA1 (via `git rev-parse`)
   - UTC build timestamp
   - Debug / development build flags
   - Scripting backend and bundle identifier
   - Active scripting defines
   - Build machine name and OS
   - A unique build GUID
4. At runtime, call `BuildInfoData.Load()` to retrieve the asset from Resources.

## Runtime Usage

```csharp
using BuildInfo;

var info = BuildInfoData.Load();
Debug.Log($"Version: {info.appVersion}  Commit: {info.gitSha1[..7]}  Built: {info.buildTimestamp}");
```

`BuildInfoData.Load()` returns `null` if the asset has not been generated yet (i.e., a build has never been run).

## Data Fields

| Field | Description |
|---|---|
| `appVersion` | `Application.version` at build time |
| `unityVersion` | Unity editor version |
| `androidVersionCode` | Android `bundleVersionCode` |
| `iosBuildNumber` | iOS build number |
| `gitBranch` | Active Git branch |
| `gitSha1` | Full Git commit hash |
| `buildTimestamp` | ISO 8601 UTC timestamp |
| `isDebugBuild` | `Debug.isDebugBuild` equivalent |
| `isDevelopmentBuild` | Development build flag |
| `scriptingBackend` | Mono / IL2CPP / etc. |
| `bundleIdentifier` | App bundle ID |
| `scriptingDefines` | Semicolon-separated active defines |
| `buildMachine` | Hostname of the build machine |
| `buildOS` | OS of the build machine |
| `buildGuid` | Unique GUID per build |

## Requirements

- Unity 2019.4 or later (uses Assembly Definitions and `IPreprocessBuildWithReport`)
- Git must be available on the `PATH` of the build machine for branch/SHA capture

## Installation

Copy the `Assets/BuildInfo` folder into your Unity project. The Editor assembly will register the build hook automatically — no manual setup required.

## Notes

- The `BuildInfo.asset` file is written into a `Resources` folder so it can be loaded at runtime without an asset bundle.
- The custom inspector marks all fields read-only to prevent accidental manual edits; data is only written by the pre-build hook.
- If Git commands fail (no repository, Git not installed), those fields are left empty and a warning is logged — the build continues normally.
