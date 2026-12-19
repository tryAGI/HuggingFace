
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchVpsResponseStatusDiskChangeState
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
    public static class PatchVpsResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchVpsResponseStatusDiskChangeState value)
        {
            return value switch
            {
                PatchVpsResponseStatusDiskChangeState.Failed => "failed",
                PatchVpsResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchVpsResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => PatchVpsResponseStatusDiskChangeState.Failed,
                "in_progress" => PatchVpsResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}