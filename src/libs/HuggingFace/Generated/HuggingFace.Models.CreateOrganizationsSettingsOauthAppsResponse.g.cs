
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateOrganizationsSettingsOauthAppsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requiresApproval")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RequiresApproval { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationsSettingsOauthAppsResponse" /> class.
        /// </summary>
        /// <param name="requiresApproval"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOrganizationsSettingsOauthAppsResponse(
            bool requiresApproval)
        {
            this.RequiresApproval = requiresApproval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationsSettingsOauthAppsResponse" /> class.
        /// </summary>
        public CreateOrganizationsSettingsOauthAppsResponse()
        {
        }

    }
}