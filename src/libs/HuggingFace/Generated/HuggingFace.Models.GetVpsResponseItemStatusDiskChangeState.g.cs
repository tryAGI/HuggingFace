
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsResponseItemStatusDiskChangeState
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
    public static class GetVpsResponseItemStatusDiskChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsResponseItemStatusDiskChangeState value)
        {
            return value switch
            {
                GetVpsResponseItemStatusDiskChangeState.Failed => "failed",
                GetVpsResponseItemStatusDiskChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsResponseItemStatusDiskChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => GetVpsResponseItemStatusDiskChangeState.Failed,
                "in_progress" => GetVpsResponseItemStatusDiskChangeState.InProgress,
                _ => null,
            };
        }
    }
}