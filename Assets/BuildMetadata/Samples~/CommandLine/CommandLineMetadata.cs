using System;
using System.Globalization;

namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class CommandLineMetadata
    {
        private readonly string[] m_Arguments = Environment.GetCommandLineArgs();

        public string CliReleaseChannel => ReadArgument("-imaginariReleaseChannel") ?? "local";

        public int CliContentRevision =>
            int.TryParse(ReadArgument("-imaginariContentRevision"), NumberStyles.None,
                CultureInfo.InvariantCulture, out var revision) ? revision : 0;

        private string ReadArgument(string name)
        {
            for (var index = 1; index < m_Arguments.Length - 1; index++)
            {
                if (m_Arguments[index] == name &&
                    !m_Arguments[index + 1].StartsWith("-", StringComparison.Ordinal))
                {
                    return m_Arguments[index + 1];
                }
            }

            return null;
        }
    }
}
