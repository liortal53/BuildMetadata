# Player Settings Snapshot

Choose values in **Edit > Project Settings > Player**, then enter Play Mode or build the player. The sample reads selected values directly from Unity's Editor-only `PlayerSettings` API and stores them as individual fields. Use these fields from a runtime script:

```csharp
var metadata = BuildMetadata.Build.Metadata;
Debug.Log(
    $"Color space: {metadata.PlayerColorSpace}, " +
    $"Default window: {metadata.PlayerDefaultScreenWidth}x{metadata.PlayerDefaultScreenHeight}, " +
    $"Run in background: {metadata.PlayerRunInBackground}, " +
    $"Strip engine code: {metadata.PlayerStripEngineCode}");
```

To capture another setting, add a public property and assign it from `UnityEditor.PlayerSettings` in the constructor.

The included assembly reference compiles the provider into `BuildMetadata.Runtime`. Keep the property declarations available in both Editor and player compilations so the generator creates the same metadata fields in both. The `UNITY_EDITOR` guard covers the calls that read those settings.
