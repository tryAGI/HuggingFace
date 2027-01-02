
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateVpsDiskResponseStatusDiskChangeState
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
    public static class CreateVpsDiskResponseStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVpsDiskResponseStatusDiskChangeState value)
        {
            return value switch
            {
                CreateVpsDiskResponseStatusDiskChangeState.Failed => "failed",
                CreateVpsDiskResponseStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVpsDiskResponseStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => CreateVpsDiskResponseStatusDiskChangeState.Failed,
                "in_progress" => CreateVpsDiskResponseStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}