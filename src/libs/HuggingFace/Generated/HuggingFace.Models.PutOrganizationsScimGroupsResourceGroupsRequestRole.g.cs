
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public enum PutOrganizationsScimGroupsResourceGroupsRequestRole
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
    public static class PutOrganizationsScimGroupsResourceGroupsRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutOrganizationsScimGroupsResourceGroupsRequestRole value)
        {
            return value switch
            {
                PutOrganizationsScimGroupsResourceGroupsRequestRole.Admin => "admin",
                PutOrganizationsScimGroupsResourceGroupsRequestRole.Contributor => "contributor",
                PutOrganizationsScimGroupsResourceGroupsRequestRole.Inherit => "inherit",
                PutOrganizationsScimGroupsResourceGroupsRequestRole.NoAccess => "no_access",
                PutOrganizationsScimGroupsResourceGroupsRequestRole.Read => "read",
                PutOrganizationsScimGroupsResourceGroupsRequestRole.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutOrganizationsScimGroupsResourceGroupsRequestRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PutOrganizationsScimGroupsResourceGroupsRequestRole.Admin,
                "contributor" => PutOrganizationsScimGroupsResourceGroupsRequestRole.Contributor,
                "inherit" => PutOrganizationsScimGroupsResourceGroupsRequestRole.Inherit,
                "no_access" => PutOrganizationsScimGroupsResourceGroupsRequestRole.NoAccess,
                "read" => PutOrganizationsScimGroupsResourceGroupsRequestRole.Read,
                "write" => PutOrganizationsScimGroupsResourceGroupsRequestRole.Write,
                _ => null,
            };
        }
    }
}