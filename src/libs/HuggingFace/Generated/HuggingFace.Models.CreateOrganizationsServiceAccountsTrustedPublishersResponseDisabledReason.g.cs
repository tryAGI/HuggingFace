
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReason
    {
        /// <summary>
        ///
        /// </summary>
        Lockout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReason value)
        {
            return value switch
            {
                CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReason.Lockout => "lockout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "lockout" => CreateOrganizationsServiceAccountsTrustedPublishersResponseDisabledReason.Lockout,
                _ => null,
            };
        }
    }
}