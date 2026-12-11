
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// CPU architecture of the job, for `availability`<br/>
    /// Default Value: amd64
    /// </summary>
    public enum GetJobsHardwareArch
    {
        /// <summary>
        ///
        /// </summary>
        Amd64,
        /// <summary>
        ///
        /// </summary>
        Arm64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetJobsHardwareArchExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetJobsHardwareArch value)
        {
            return value switch
            {
                GetJobsHardwareArch.Amd64 => "amd64",
                GetJobsHardwareArch.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetJobsHardwareArch? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => GetJobsHardwareArch.Amd64,
                "arm64" => GetJobsHardwareArch.Arm64,
                _ => null,
            };
        }
    }
}