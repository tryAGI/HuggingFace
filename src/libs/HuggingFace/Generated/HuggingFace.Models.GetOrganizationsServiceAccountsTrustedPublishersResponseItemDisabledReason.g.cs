
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason
    {
        /// <summary>
        ///
        /// </summary>
        Lockout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason value)
        {
            return value switch
            {
                GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason.Lockout => "lockout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "lockout" => GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabledReason.Lockout,
                _ => null,
            };
        }
    }
}