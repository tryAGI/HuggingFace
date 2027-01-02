
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// `pending` while the token awaits an administrator's decision, `approved` once it may act on the organization, `denied` if an administrator refused it, `revoked` if an administrator withdrew access it had already been granted, and `exempt` for `read` and `write` tokens created before the organization exempted existing tokens from its token policy: they work without being fine-grained or approved, and an administrator can still revoke them
    /// </summary>
    public enum GetOrganizationsSettingsTokensResponseItemAuthorizationStatus
    {
        /// <summary>
        /// they work without being fine-grained or approved, and an administrator can still revoke them
        /// </summary>
        Approved,
        /// <summary>
        /// they work without being fine-grained or approved, and an administrator can still revoke them
        /// </summary>
        Denied,
        /// <summary>
        /// they work without being fine-grained or approved, and an administrator can still revoke them
        /// </summary>
        Exempt,
        /// <summary>
        /// they work without being fine-grained or approved, and an administrator can still revoke them
        /// </summary>
        Pending,
        /// <summary>
        /// they work without being fine-grained or approved, and an administrator can still revoke them
        /// </summary>
        Revoked,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrganizationsSettingsTokensResponseItemAuthorizationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrganizationsSettingsTokensResponseItemAuthorizationStatus value)
        {
            return value switch
            {
                GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Approved => "approved",
                GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Denied => "denied",
                GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Exempt => "exempt",
                GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Pending => "pending",
                GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrganizationsSettingsTokensResponseItemAuthorizationStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Approved,
                "denied" => GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Denied,
                "exempt" => GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Exempt,
                "pending" => GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Pending,
                "revoked" => GetOrganizationsSettingsTokensResponseItemAuthorizationStatus.Revoked,
                _ => null,
            };
        }
    }
}