
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetOrganizationsSettingsOauthAppsResponseItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemApp App { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.GetOrganizationsSettingsOauthAppsResponseItemStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requested")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemRequested Requested { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decided")]
        public global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemDecided? Decided { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsSettingsOauthAppsResponseItem" /> class.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="status"></param>
        /// <param name="requested"></param>
        /// <param name="decided"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetOrganizationsSettingsOauthAppsResponseItem(
            global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemApp app,
            global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemStatus status,
            global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemRequested requested,
            global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItemDecided? decided)
        {
            this.App = app ?? throw new global::System.ArgumentNullException(nameof(app));
            this.Status = status;
            this.Requested = requested ?? throw new global::System.ArgumentNullException(nameof(requested));
            this.Decided = decided;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsSettingsOauthAppsResponseItem" /> class.
        /// </summary>
        public GetOrganizationsSettingsOauthAppsResponseItem()
        {
        }

    }
}