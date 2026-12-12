using System;

namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class CiEnvironmentMetadata
    {
        public string CiPipelineId => Environment.GetEnvironmentVariable("CI_PIPELINE_ID") ?? "local";
        public string CiJobUrl => Environment.GetEnvironmentVariable("CI_JOB_URL") ?? "";
    }
}
