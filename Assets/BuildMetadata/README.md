# Build Metadata

`com.liortal.buildmetadata` — A lightweight Unity utility that automatically captures and stores build metadata at build time, making it accessible at runtime.

## Overview

Build Metadata hooks into the Unity build pipeline via `IPreprocessBuildWithReport` to record a snapshot of your project state before every build. The snapshot is written to `Resources` as JSON and deserialized at runtime through a clean static API.

Custom fields are added via a **Roslyn source generator**: mark a class with `[CustomBuildMetadata]` and its properties are automatically folded into `BuildMetadataData` at compile time and populated at build time — no boilerplate, no separate JSON files.

**What is captured out of the box:**
- App version, Unity version, bundle identifier
- Git branch and full commit SHA1
- UTC build timestamp and unique build GUID
- Debug / development build flags
- Scripting backend (Mono / IL2CPP)
- Active scripting define symbols
- Android version code / iOS build number
- Build machine hostname and OS

---

## Package Structure

```
Assets/BuildMetadata/
├── Editor/
│   ├── BuildMetadataUpdater.cs         # IPreprocessBuildWithReport hook
│   ├── Utilities/
│   │   └── GitUtility.cs               # Git command runner
│   └── BuildMetadata.Editor.asmdef
└── Runtime/
    ├── BuildMetadataData.cs            # Partial, immutable data container
    ├── Build.cs                        # Static runtime API: Build.Metadata
    ├── CustomBuildMetadataAttribute.cs # [CustomBuildMetadata] attribute
    ├── Analyzers/
    │   └── BuildMetadata.Generator.dll # Roslyn source generator (RoslynAnalyzer)
    ├── Samples/
    │   └── SampleBuildMetadata.cs      # Example [CustomBuildMetadata] class
    ├── Resources/                      # Auto-created on first build
    │   └── BuildMetadata.json
    └── BuildMetadata.Runtime.asmdef

BuildMetadata.Generator/               # Generator source (outside Unity, .NET project)
├── BuildMetadata.Generator.csproj
└── CustomBuildMetadataGenerator.cs
```

---

## How It Works

1. A Unity build is initiated.
2. `BuildMetadataUpdater.OnPreprocessBuild()` runs automatically at callback order `0`.
3. A `BuildMetadataData` object is constructed with all core fields.
4. `BuildMetadataUpdater` discovers all classes marked `[CustomBuildMetadata]` via `TypeCache`, instantiates each, reads their public properties, and sets the corresponding generated backing fields via reflection.
5. The unified object is serialized to `Resources/BuildMetadata.json`.
6. At runtime, `Build.Metadata` deserializes this JSON lazily on first access.

---

## Runtime API

### `Build.Metadata` — Access all metadata

```csharp
using BuildMetadata;

BuildMetadataData info = Build.Metadata;

// Returns null if no build has been run yet (JSON asset not present)
if (info != null)
{
    Debug.Log($"Version : {info.AppVersion}");
    Debug.Log($"Commit  : {info.GitSha1.Substring(0, 7)}  Branch: {info.GitBranch}");
    Debug.Log($"Built   : {info.BuildTimestamp}  on {info.BuildMachine}");
}
```

### `Build.ClearCache()` — Force reload

```csharp
// Forces Build.Metadata to reload from Resources on next access.
// Useful in Editor play-mode after triggering a manual build.
Build.ClearCache();
```

---

## Core Data Fields

All properties are read-only. Backing fields are populated by `BuildMetadataUpdater`.

| Property | Type | Description |
|---|---|---|
| `AppVersion` | `string` | `Application.version` at build time |
| `UnityVersion` | `string` | Unity editor version (e.g. `"2022.3.0f1"`) |
| `AndroidVersionCode` | `int` | Android `bundleVersionCode`; `0` on non-Android builds |
| `IosBuildNumber` | `string` | iOS build number; empty on non-iOS builds |
| `GitBranch` | `string` | Active Git branch; empty if Git was unavailable |
| `GitSha1` | `string` | Full 40-character Git commit hash; empty if Git was unavailable |
| `BuildTimestamp` | `string` | ISO 8601 UTC timestamp when the build started |
| `IsDebugBuild` | `bool` | `true` if built with debug symbols enabled |
| `IsDevelopmentBuild` | `bool` | `true` if produced as a Unity development build |
| `ScriptingBackend` | `string` | `"Mono"`, `"IL2CPP"`, etc. |
| `BundleIdentifier` | `string` | App bundle ID (e.g. `"com.company.app"`) |
| `ScriptingDefines` | `string` | Semicolon-separated active scripting define symbols |
| `BuildMachine` | `string` | Hostname of the build machine |
| `BuildOS` | `string` | OS of the build machine |
| `BuildGuid` | `string` | Unique GUID assigned by Unity per build |

---

## Custom Metadata via `[CustomBuildMetadata]`

The source generator extends `BuildMetadataData` with properties from any class you mark with `[CustomBuildMetadata]`. The class defines both the shape (what properties exist) and the values (how they are computed at build time).

### Step 1 — Define a class in the Runtime assembly

```csharp
using System;
using BuildMetadata;

[CustomBuildMetadata]
public class CIMetadata
{
    /// <summary>CI pipeline ID from the environment.</summary>
    public string CiPipelineId  => Environment.GetEnvironmentVariable("CI_PIPELINE_ID") ?? "local";

    /// <summary>User or system that triggered the build.</summary>
    public string CiTriggeredBy => Environment.GetEnvironmentVariable("CI_TRIGGERER")   ?? "unknown";

    /// <summary>True when running inside a CI environment.</summary>
    public bool   CiIsAutomated => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));
}
```

The source generator sees this class and emits:

```csharp
// BuildMetadataData.Extensions.g.cs  (auto-generated, do not edit)
public partial class BuildMetadataData
{
    [SerializeField] private string ciPipelineId;
    /// <summary>CI pipeline ID from the environment.</summary>
    public string CiPipelineId => ciPipelineId;

    [SerializeField] private string ciTriggeredBy;
    /// <summary>User or system that triggered the build.</summary>
    public string CiTriggeredBy => ciTriggeredBy;

    [SerializeField] private bool ciIsAutomated;
    /// <summary>True when running inside a CI environment.</summary>
    public bool CiIsAutomated => ciIsAutomated;
}
```

### Step 2 — Read at runtime

All properties are available directly on `Build.Metadata`:

```csharp
Debug.Log(Build.Metadata.CiPipelineId);
Debug.Log(Build.Metadata.CiIsAutomated);
```

### Property naming convention

The generator derives the backing field name by lowercasing the first character of the property name (`CiPipelineId` → `ciPipelineId`). `BuildMetadataUpdater` uses the same rule when setting values via reflection. **Property names must be unique across all `[CustomBuildMetadata]` classes.**

### XML documentation forwarding

XML doc comments on source properties are forwarded verbatim to the generated properties, so IntelliSense descriptions appear correctly on `Build.Metadata`.

---

## Supported and Unsupported

### Supported

- Public instance properties with a getter
- Property types Unity can serialize: `string`, `int`, `bool`, `float`, `double`, `long`
- XML doc comments (`///`) forwarded to generated properties
- Multiple `[CustomBuildMetadata]` classes — all are discovered and merged
- Properties that read from environment variables, files, or any code available at build time

### Not Supported

- **Properties that need `BuildReport`** — `[CustomBuildMetadata]` classes are instantiated with the default constructor and have no access to `BuildReport`. Core fields that require it (GUID, platform) are handled by `BuildMetadataUpdater` directly.
- **Fields** — only public instance properties with a getter are picked up by the generator
- **Static properties** — ignored by the generator
- **Complex / non-serializable types** — `JsonUtility` only serializes Unity-supported value types; custom classes or collections as property types will deserialize as default
- **Classes outside the Runtime assembly** — the generator only emits into the assembly where `BuildMetadataData` is defined; `[CustomBuildMetadata]` classes in other assemblies are ignored by the generator (though `BuildMetadataUpdater` will still try to populate them and log a warning about missing backing fields)

---

## Rebuilding the Source Generator

The generator DLL lives at `Runtime/Analyzers/BuildMetadata.Generator.dll`. Whenever you change `BuildMetadata.Generator/CustomBuildMetadataGenerator.cs`, rebuild and copy it:

```bash
dotnet build BuildMetadata.Generator/ -c Release
cp BuildMetadata.Generator/bin/Release/netstandard2.0/BuildMetadata.Generator.dll \
   Assets/BuildMetadata/Runtime/Analyzers/BuildMetadata.Generator.dll
```

Then reimport the DLL in Unity (**Assets → Refresh**) and regenerate project files (**Edit → Preferences → External Tools → Regenerate project files**).

---

## Requirements

- Unity **2021.2** or later (Roslyn source generator support required)
- **.NET SDK** on the build machine to rebuild the generator DLL (runtime use only requires Unity)
- **Git** on the `PATH` of the build machine for `GitBranch` and `GitSha1` to be populated

---

## Notes

- `Build.Metadata` returns `null` until a build has been run and the JSON asset exists in Resources.
- `Build.ClearCache()` forces a reload on next access — useful in Editor play-mode.
- Git failures (no repository, Git not on PATH) leave `GitBranch` and `GitSha1` empty and log a warning. The build continues normally.
- The generated `Resources/BuildMetadata.json` is always overwritten at build time. Consider adding it to `.gitignore`.
- `Build.Metadata` is not thread-safe. Access it from the main thread only.
