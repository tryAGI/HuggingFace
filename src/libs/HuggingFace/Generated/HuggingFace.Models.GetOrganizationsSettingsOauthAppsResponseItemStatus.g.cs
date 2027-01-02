
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrganizationsSettingsOauthAppsResponseItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Denied,
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationsSettingsOauthAppsResponseItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationsSettingsOauthAppsResponseItemStatus value)
        {
            return value switch
            {
                GetOrganizationsSettingsOauthAppsResponseItemStatus.Approved => "approved",
                GetOrganizationsSettingsOauthAppsResponseItemStatus.Denied => "denied",
                GetOrganizationsSettingsOauthAppsResponseItemStatus.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationsSettingsOauthAppsResponseItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => GetOrganizationsSettingsOauthAppsResponseItemStatus.Approved,
                "denied" => GetOrganizationsSettingsOauthAppsResponseItemStatus.Denied,
                "pending" => GetOrganizationsSettingsOauthAppsResponseItemStatus.Pending,
                _ => null,
            };
        }
    }
}