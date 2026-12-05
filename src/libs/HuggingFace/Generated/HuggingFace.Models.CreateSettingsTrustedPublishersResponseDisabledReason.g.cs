
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSettingsTrustedPublishersResponseDisabledReason
    {
        /// <summary>
        ///
        /// </summary>
        Lockout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSettingsTrustedPublishersResponseDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSettingsTrustedPublishersResponseDisabledReason value)
        {
            return value switch
            {
                CreateSettingsTrustedPublishersResponseDisabledReason.Lockout => "lockout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSettingsTrustedPublishersResponseDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "lockout" => CreateSettingsTrustedPublishersResponseDisabledReason.Lockout,
                _ => null,
            };
        }
    }
}