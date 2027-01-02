
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutModelsSettingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private")]
        public bool? Private { get; set; }

        /// <summary>
        /// Repository visibility. `protected` (unlisted) and `protected-listed` (listed like public) are only supported for Spaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutModelsSettingsResponseVisibilityJsonConverter))]
        public global::HuggingFace.PutModelsSettingsResponseVisibility? Visibility { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("discussionsDisabled")]
        public bool? DiscussionsDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("discussionsSorting")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutModelsSettingsResponseDiscussionsSortingJsonConverter))]
        public global::HuggingFace.PutModelsSettingsResponseDiscussionsSorting? DiscussionsSorting { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gated")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.AnyOfJsonConverter<bool?, global::HuggingFace.PutModelsSettingsResponseGated?>))]
        public global::HuggingFace.AnyOf<bool?, global::HuggingFace.PutModelsSettingsResponseGated?>? Gated { get; set; }

        /// <summary>
        /// If true, members of the owning org (except admins) must also go through the gated access-request flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgMembersGated")]
        public bool? OrgMembersGated { get; set; }

        /// <summary>
        /// What Hugging Face shares with the repo authors when a user requests access. Defaults to the username and email.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedProfileSharing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.AnyOfJsonConverter<global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant2>))]
        public global::HuggingFace.AnyOf<global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant2>? GatedProfileSharing { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedNotificationsEmail")]
        public string? GatedNotificationsEmail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedNotificationsMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutModelsSettingsResponseGatedNotificationsModeJsonConverter))]
        public global::HuggingFace.PutModelsSettingsResponseGatedNotificationsMode? GatedNotificationsMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutModelsSettingsResponse" /> class.
        /// </summary>
        /// <param name="private"></param>
        /// <param name="visibility">
        /// Repository visibility. `protected` (unlisted) and `protected-listed` (listed like public) are only supported for Spaces.
        /// </param>
        /// <param name="discussionsDisabled"></param>
        /// <param name="discussionsSorting"></param>
        /// <param name="gated"></param>
        /// <param name="orgMembersGated">
        /// If true, members of the owning org (except admins) must also go through the gated access-request flow.
        /// </param>
        /// <param name="gatedProfileSharing">
        /// What Hugging Face shares with the repo authors when a user requests access. Defaults to the username and email.
        /// </param>
        /// <param name="gatedNotificationsEmail"></param>
        /// <param name="gatedNotificationsMode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutModelsSettingsResponse(
            bool? @private,
            global::HuggingFace.PutModelsSettingsResponseVisibility? visibility,
            bool? discussionsDisabled,
            global::HuggingFace.PutModelsSettingsResponseDiscussionsSorting? discussionsSorting,
            global::HuggingFace.AnyOf<bool?, global::HuggingFace.PutModelsSettingsResponseGated?>? gated,
            bool? orgMembersGated,
            global::HuggingFace.AnyOf<global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutModelsSettingsResponseGatedProfileSharingVariant2>? gatedProfileSharing,
            string? gatedNotificationsEmail,
            global::HuggingFace.PutModelsSettingsResponseGatedNotificationsMode? gatedNotificationsMode)
        {
            this.Private = @private;
            this.Visibility = visibility;
            this.DiscussionsDisabled = discussionsDisabled;
            this.DiscussionsSorting = discussionsSorting;
            this.Gated = gated;
            this.OrgMembersGated = orgMembersGated;
            this.GatedProfileSharing = gatedProfileSharing;
            this.GatedNotificationsEmail = gatedNotificationsEmail;
            this.GatedNotificationsMode = gatedNotificationsMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutModelsSettingsResponse" /> class.
        /// </summary>
        public PutModelsSettingsResponse()
        {
        }

    }
}