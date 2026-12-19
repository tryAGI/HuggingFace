
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetSettingsTrustedPublishersResponseItemDisabledReason
    {
        /// <summary>
        ///
        /// </summary>
        Lockout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetSettingsTrustedPublishersResponseItemDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSettingsTrustedPublishersResponseItemDisabledReason value)
        {
            return value switch
            {
                GetSettingsTrustedPublishersResponseItemDisabledReason.Lockout => "lockout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSettingsTrustedPublishersResponseItemDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "lockout" => GetSettingsTrustedPublishersResponseItemDisabledReason.Lockout,
                _ => null,
            };
        }
    }
}