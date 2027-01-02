
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateOrganizationsSettingsTokensResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforceFineGrained")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnforceFineGrained { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exemptExistingClassicTokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ExemptExistingClassicTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requiresApproval")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RequiresApproval { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requiresRepoScope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RequiresRepoScope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationsSettingsTokensResponse" /> class.
        /// </summary>
        /// <param name="enforceFineGrained"></param>
        /// <param name="exemptExistingClassicTokens"></param>
        /// <param name="requiresApproval"></param>
        /// <param name="requiresRepoScope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOrganizationsSettingsTokensResponse(
            bool enforceFineGrained,
            bool exemptExistingClassicTokens,
            bool requiresApproval,
            bool requiresRepoScope)
        {
            this.EnforceFineGrained = enforceFineGrained;
            this.ExemptExistingClassicTokens = exemptExistingClassicTokens;
            this.RequiresApproval = requiresApproval;
            this.RequiresRepoScope = requiresRepoScope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationsSettingsTokensResponse" /> class.
        /// </summary>
        public CreateOrganizationsSettingsTokensResponse()
        {
        }

    }
}