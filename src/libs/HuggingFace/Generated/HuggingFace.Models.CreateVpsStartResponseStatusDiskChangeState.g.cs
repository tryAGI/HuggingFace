
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStartResponseStatusDiskChangeState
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
    public static class CreateVpsStartResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStartResponseStatusDiskChangeState value)
        {
            return value switch
            {
                CreateVpsStartResponseStatusDiskChangeState.Failed => "failed",
                CreateVpsStartResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStartResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => CreateVpsStartResponseStatusDiskChangeState.Failed,
                "in_progress" => CreateVpsStartResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}