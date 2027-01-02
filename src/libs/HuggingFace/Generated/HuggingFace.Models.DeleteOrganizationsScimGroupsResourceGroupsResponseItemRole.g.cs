
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole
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
    public static class DeleteOrganizationsScimGroupsResourceGroupsResponseItemRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole value)
        {
            return value switch
            {
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Admin => "admin",
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Contributor => "contributor",
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Inherit => "inherit",
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.NoAccess => "no_access",
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Read => "read",
                DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Admin,
                "contributor" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Contributor,
                "inherit" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Inherit,
                "no_access" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.NoAccess,
                "read" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Read,
                "write" => DeleteOrganizationsScimGroupsResourceGroupsResponseItemRole.Write,
                _ => null,
            };
        }
    }
}