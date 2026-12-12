# CI Environment Variables

Set `CI_PIPELINE_ID=1234` and `CI_JOB_URL=https://ci.example.com/jobs/1234` in the environment that launches Unity. Enter Play Mode or run a build, then inspect `Build.Metadata.CiPipelineId` and `Build.Metadata.CiJobUrl`. The sample reads those two variables explicitly. Keep tokens and credentials out of values included in a player build.

The included assembly reference compiles this sample's provider into `BuildMetadata.Runtime`, where the source generator adds its properties to `BuildMetadataData`.
