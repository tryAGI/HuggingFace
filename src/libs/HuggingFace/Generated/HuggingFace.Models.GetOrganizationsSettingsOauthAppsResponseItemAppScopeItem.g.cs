
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem
    {
        /// <summary>
        ///
        /// </summary>
        ContributeRepos,
        /// <summary>
        ///
        /// </summary>
        Email,
        /// <summary>
        ///
        /// </summary>
        GatedRepos,
        /// <summary>
        ///
        /// </summary>
        InferenceApi,
        /// <summary>
        ///
        /// </summary>
        Jobs,
        /// <summary>
        ///
        /// </summary>
        ManageRepos,
        /// <summary>
        ///
        /// </summary>
        ManageRepos_containers,
        /// <summary>
        ///
        /// </summary>
        Openid,
        /// <summary>
        ///
        /// </summary>
        Profile,
        /// <summary>
        ///
        /// </summary>
        ReadBilling,
        /// <summary>
        ///
        /// </summary>
        ReadCollections,
        /// <summary>
        ///
        /// </summary>
        ReadEndpoints,
        /// <summary>
        ///
        /// </summary>
        ReadMcp,
        /// <summary>
        ///
        /// </summary>
        ReadMemberships,
        /// <summary>
        ///
        /// </summary>
        ReadNetworkSecurity,
        /// <summary>
        ///
        /// </summary>
        ReadRepos,
        /// <summary>
        ///
        /// </summary>
        RequestGatedRepos,
        /// <summary>
        ///
        /// </summary>
        Vps,
        /// <summary>
        ///
        /// </summary>
        Webhooks,
        /// <summary>
        ///
        /// </summary>
        WriteCollections,
        /// <summary>
        ///
        /// </summary>
        WriteDiscussions,
        /// <summary>
        ///
        /// </summary>
        WriteEndpoints,
        /// <summary>
        ///
        /// </summary>
        WriteNetworkSecurity,
        /// <summary>
        ///
        /// </summary>
        WriteRepos,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationsSettingsOauthAppsResponseItemAppScopeItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem value)
        {
            return value switch
            {
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ContributeRepos => "contribute-repos",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Email => "email",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.GatedRepos => "gated-repos",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.InferenceApi => "inference-api",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Jobs => "jobs",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ManageRepos => "manage-repos",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ManageRepos_containers => "manage-repos:containers",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Openid => "openid",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Profile => "profile",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadBilling => "read-billing",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadCollections => "read-collections",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadEndpoints => "read-endpoints",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadMcp => "read-mcp",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadMemberships => "read-memberships",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadNetworkSecurity => "read-network-security",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadRepos => "read-repos",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.RequestGatedRepos => "request-gated-repos",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Vps => "vps",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Webhooks => "webhooks",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteCollections => "write-collections",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteDiscussions => "write-discussions",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteEndpoints => "write-endpoints",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteNetworkSecurity => "write-network-security",
                GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteRepos => "write-repos",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem? ToEnum(string value)
        {
            return value switch
            {
                "contribute-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ContributeRepos,
                "email" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Email,
                "gated-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.GatedRepos,
                "inference-api" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.InferenceApi,
                "jobs" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Jobs,
                "manage-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ManageRepos,
                "manage-repos:containers" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ManageRepos_containers,
                "openid" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Openid,
                "profile" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Profile,
                "read-billing" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadBilling,
                "read-collections" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadCollections,
                "read-endpoints" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadEndpoints,
                "read-mcp" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadMcp,
                "read-memberships" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadMemberships,
                "read-network-security" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadNetworkSecurity,
                "read-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.ReadRepos,
                "request-gated-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.RequestGatedRepos,
                "vps" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Vps,
                "webhooks" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.Webhooks,
                "write-collections" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteCollections,
                "write-discussions" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteDiscussions,
                "write-endpoints" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteEndpoints,
                "write-network-security" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteNetworkSecurity,
                "write-repos" => GetOrganizationsSettingsOauthAppsResponseItemAppScopeItem.WriteRepos,
                _ => null,
            };
        }
    }
}