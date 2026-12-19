
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsRestartResponseStatusDiskChangeState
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
    public static class CreateVpsRestartResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsRestartResponseStatusDiskChangeState value)
        {
            return value switch
            {
                CreateVpsRestartResponseStatusDiskChangeState.Failed => "failed",
                CreateVpsRestartResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsRestartResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => CreateVpsRestartResponseStatusDiskChangeState.Failed,
                "in_progress" => CreateVpsRestartResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}