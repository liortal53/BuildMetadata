# Project Config Asset

Select the included `Example Build Config` asset in the sample's `Editor` folder. Edit **Release Label** or **Backend Region** in the Inspector, then enter Play Mode or build. Read the captured values from `Build.Metadata.ConfigReleaseLabel` and `Build.Metadata.ConfigBackendRegion`. The provider resolves the sample asset by GUID, so it still works if you move it within the project.

The included assembly reference compiles this sample's provider into `BuildMetadata.Runtime`, where the source generator adds its properties to `BuildMetadataData`.
