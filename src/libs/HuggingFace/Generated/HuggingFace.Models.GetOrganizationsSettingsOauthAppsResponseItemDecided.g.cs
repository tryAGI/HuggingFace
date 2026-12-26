
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetOrganizationsSettingsOauthAppsResponseItemDecided
    {
        /// <summary>
        /// Unset if the user was deleted
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("by")]
        public global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemDecidedBy? By { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime At { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsSettingsOauthAppsResponseItemDecided" /> class.
        /// </summary>
        /// <param name="at"></param>
        /// <param name="by">
        /// Unset if the user was deleted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetOrganizationsSettingsOauthAppsResponseItemDecided(
            global::System.DateTime at,
            global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemDecidedBy? by)
        {
            this.By = by;
            this.At = at;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsSettingsOauthAppsResponseItemDecided" /> class.
        /// </summary>
        public GetOrganizationsSettingsOauthAppsResponseItemDecided()
        {
        }

    }
}