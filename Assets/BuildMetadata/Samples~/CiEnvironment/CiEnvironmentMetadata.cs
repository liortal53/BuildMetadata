using System;

namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class CiEnvironmentMetadata
    {
        /// <summary>CI pipeline identifier, or local for a local build.</summary>
        public string CiPipelineId => Environment.GetEnvironmentVariable("CI_PIPELINE_ID") ?? "local";
        /// <summary>URL of the CI job that produced the build, if available.</summary>
        public string CiJobUrl => Environment.GetEnvironmentVariable("CI_JOB_URL") ?? "";
    }
}
