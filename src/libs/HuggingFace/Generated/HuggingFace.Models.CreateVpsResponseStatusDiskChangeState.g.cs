
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsResponseStatusDiskChangeState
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
    public static class CreateVpsResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsResponseStatusDiskChangeState value)
        {
            return value switch
            {
                CreateVpsResponseStatusDiskChangeState.Failed => "failed",
                CreateVpsResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => CreateVpsResponseStatusDiskChangeState.Failed,
                "in_progress" => CreateVpsResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}