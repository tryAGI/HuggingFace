
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetVpsDiskResponseChangeState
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
    public static class GetVpsDiskResponseChangeStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsDiskResponseChangeState value)
        {
            return value switch
            {
                GetVpsDiskResponseChangeState.Failed => "failed",
                GetVpsDiskResponseChangeState.InProgress => "in_progress",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsDiskResponseChangeState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => GetVpsDiskResponseChangeState.Failed,
                "in_progress" => GetVpsDiskResponseChangeState.InProgress,
                _ => null,
            };
        }
    }
}