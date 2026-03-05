# BuildMetadata

A lightweight Unity utility that automatically captures and stores build metadata at compile time, making it accessible at runtime.

## Overview

BuildMetadata hooks into the Unity build pipeline to record snapshot data before every build — including version strings, Git branch/commit, timestamp, platform settings, and more. At runtime, your game or application loads this data from Resources to display or log it anywhere.

## Project Structure

```
Assets/BuildMetadata/
├── Editor/
│   ├── BuildMetadataUpdater.cs           # IPreprocessBuildWithReport hook — writes core data and runs contributors
│   ├── IBuildMetadataContributor.cs      # Interface for custom extension contributors
│   ├── BuildMetadataContributorBase.cs   # Generic base class for contributors (recommended)
│   └── BuildMetadata.Editor.asmdef
└── Runtime/
    ├── BuildMetadataData.cs              # Immutable data container with read-only properties
    ├── Build.cs                          # Static runtime API — Build.Data and Build.GetExtension<T>()
    └── BuildMetadata.Runtime.asmdef
```

## How It Works

1. A Unity build is initiated.
2. `BuildMetadataUpdater.OnPreprocessBuild()` runs automatically (callback order 0).
3. It writes `Assets/BuildMetadata/Resources/BuildMetadata.json` with current values:
   - App and Unity versions
   - Android version code / iOS build number
   - Git branch and commit SHA1 (via `git rev-parse`)
   - UTC build timestamp
   - Debug / development build flags
   - Scripting backend and bundle identifier
   - Active scripting defines
   - Build machine name and OS
   - A unique build GUID
4. Any discovered `IBuildMetadataContributor` implementations are invoked to write extension JSON files.
5. At runtime, access data via `Build.Data` or `Build.GetExtension<T>()`.

## Runtime Usage

### Core data

```csharp
using BuildMetadata;

var info = Build.Data;
Debug.Log($"Version: {info.AppVersion}  Commit: {info.GitSha1[..7]}  Built: {info.BuildTimestamp}");
```

`Build.Data` returns `null` if no build has been run yet (asset not generated).

### Extension data

```csharp
using BuildMetadata;

var ci = Build.GetExtension<MyCIData>();
Debug.Log(ci?.pipelineId);
```

## Data Fields

| Property | Description |
|---|---|
| `AppVersion` | `Application.version` at build time |
| `UnityVersion` | Unity editor version |
| `AndroidVersionCode` | Android `bundleVersionCode` |
| `IosBuildNumber` | iOS build number |
| `GitBranch` | Active Git branch |
| `GitSha1` | Full Git commit hash |
| `BuildTimestamp` | ISO 8601 UTC timestamp |
| `IsDebugBuild` | `Debug.isDebugBuild` equivalent |
| `IsDevelopmentBuild` | Development build flag |
| `ScriptingBackend` | Mono / IL2CPP / etc. |
| `BundleIdentifier` | App bundle ID |
| `ScriptingDefines` | Semicolon-separated active defines |
| `BuildMachine` | Hostname of the build machine |
| `BuildOS` | OS of the build machine |
| `BuildGuid` | Unique GUID per build |

## Extension System

You can contribute custom build-time data by implementing `IBuildMetadataContributor`. Implementations are discovered automatically via reflection — no registration required.

The recommended approach is to subclass `BuildMetadataContributorBase<T>`:

```csharp
// 1. Define your data class (Runtime assembly):
[Serializable]
public class MyCIData
{
    public string pipelineId;
    public string triggeredBy;
}

// 2. Define your contributor (Editor assembly):
public class MyCIContributor : BuildMetadataContributorBase<MyCIData>
{
    protected override MyCIData GetData(BuildReport report)
    {
        return new MyCIData
        {
            pipelineId  = Environment.GetEnvironmentVariable("CI_PIPELINE_ID"),
            triggeredBy = Environment.GetEnvironmentVariable("CI_TRIGGERER"),
        };
    }
}

// 3. Read at runtime:
var ci = Build.GetExtension<MyCIData>();
Debug.Log(ci.pipelineId);
```

Extension data is stored as `Resources/BuildMetadata_{TypeName}.json` and loaded on demand.

## Requirements

- Unity 2019.4 or later (uses Assembly Definitions and `IPreprocessBuildWithReport`)
- Git must be available on the `PATH` of the build machine for branch/SHA capture

## Installation

Copy the `Assets/BuildMetadata` folder into your Unity project. The Editor assembly will register the build hook automatically — no manual setup required.

## Notes

- Core metadata is stored as `Resources/BuildMetadata.json` (loaded via `Build.Data`).
- Extension metadata is stored as `Resources/BuildMetadata_{TypeName}.json` (loaded via `Build.GetExtension<T>()`).
- If Git commands fail (no repository, Git not installed), those fields are left empty and a warning is logged — the build continues normally.
- Call `Build.ClearCache()` in Editor play-mode or when hot-reloading assets to force a reload from Resources.
