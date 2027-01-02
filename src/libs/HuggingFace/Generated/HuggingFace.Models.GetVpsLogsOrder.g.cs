
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// JSON only
    /// </summary>
    public enum GetVpsLogsOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetVpsLogsOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetVpsLogsOrder value)
        {
            return value switch
            {
                GetVpsLogsOrder.Asc => "asc",
                GetVpsLogsOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetVpsLogsOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => GetVpsLogsOrder.Asc,
                "desc" => GetVpsLogsOrder.Desc,
                _ => null,
            };
        }
    }
}