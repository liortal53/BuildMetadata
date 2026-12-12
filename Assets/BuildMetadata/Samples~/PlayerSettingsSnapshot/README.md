# Player Settings Snapshot

Save your project settings and launch Unity with `IMAGINARI_CAPTURE_PLAYER_SETTINGS=1`. Enter Play Mode or build the player, then read `Build.Metadata.SavedPlayerSettingsSnapshot`. The sample stores the full contents of `ProjectSettings/ProjectSettings.asset` as one string. This covers the settings saved in that file. Build Profile overrides, unsaved edits, and settings stored in other files are outside its scope.

Use the opt-in for internal builds only. The raw snapshot ships in the player and can expose project settings such as signing or service configuration. Leave the variable unset for builds you distribute.

The included assembly reference compiles this sample's provider into `BuildMetadata.Runtime`, where the source generator adds its properties to `BuildMetadataData`.
