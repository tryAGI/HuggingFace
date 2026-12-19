
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsResponseStatusDiskChangeState
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetVpsResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsResponseStatusDiskChangeState value)
        {
            return value switch
            {
                GetVpsResponseStatusDiskChangeState.Failed => "failed",
                GetVpsResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => GetVpsResponseStatusDiskChangeState.Failed,
                "in_progress" => GetVpsResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}