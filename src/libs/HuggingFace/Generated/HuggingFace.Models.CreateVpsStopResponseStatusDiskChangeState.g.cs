
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsStopResponseStatusDiskChangeState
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
    public static class CreateVpsStopResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsStopResponseStatusDiskChangeState value)
        {
            return value switch
            {
                CreateVpsStopResponseStatusDiskChangeState.Failed => "failed",
                CreateVpsStopResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsStopResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => CreateVpsStopResponseStatusDiskChangeState.Failed,
                "in_progress" => CreateVpsStopResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}