# Command-Line Build Arguments

Append `-imaginariReleaseChannel beta -imaginariContentRevision 42` to the Unity Editor command that opens your project or runs your existing batch build method. Enter Play Mode or complete the build, then read `Build.Metadata.CliReleaseChannel` and `Build.Metadata.CliContentRevision`. Missing or invalid revisions default to zero.

The included assembly reference compiles this sample's provider into `BuildMetadata.Runtime`, where the source generator adds its properties to `BuildMetadataData`.
