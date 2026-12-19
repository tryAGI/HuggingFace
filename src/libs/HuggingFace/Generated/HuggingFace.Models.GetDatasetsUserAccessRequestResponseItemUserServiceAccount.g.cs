
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// Present when the requester is a service account acting for an organization
    /// </summary>
    public sealed partial class GetDatasetsUserAccessRequestResponseItemUserServiceAccount
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgName")]
        public string? OrgName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDatasetsUserAccessRequestResponseItemUserServiceAccount" /> class.
        /// </summary>
        /// <param name="orgName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDatasetsUserAccessRequestResponseItemUserServiceAccount(
            string? orgName)
        {
            this.OrgName = orgName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDatasetsUserAccessRequestResponseItemUserServiceAccount" /> class.
        /// </summary>
        public GetDatasetsUserAccessRequestResponseItemUserServiceAccount()
        {
        }

    }
}