
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PutOrganizationsScimGroupsResourceGroupsResponseItemRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Contributor,
        /// <summary>
        ///
        /// </summary>
        Inherit,
        /// <summary>
        ///
        /// </summary>
        NoAccess,
        /// <summary>
        ///
        /// </summary>
        Read,
        /// <summary>
        ///
        /// </summary>
        Write,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutOrganizationsScimGroupsResourceGroupsResponseItemRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutOrganizationsScimGroupsResourceGroupsResponseItemRole value)
        {
            return value switch
            {
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Admin => "admin",
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Contributor => "contributor",
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Inherit => "inherit",
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.NoAccess => "no_access",
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Read => "read",
                PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutOrganizationsScimGroupsResourceGroupsResponseItemRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Admin,
                "contributor" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Contributor,
                "inherit" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Inherit,
                "no_access" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.NoAccess,
                "read" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Read,
                "write" => PutOrganizationsScimGroupsResourceGroupsResponseItemRole.Write,
                _ => null,
            };
        }
    }
}