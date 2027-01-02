
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutDatasetsSettingsResponse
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutDatasetsSettingsResponseVisibilityJsonConverter))]
        public global::HuggingFace.PutDatasetsSettingsResponseVisibility? Visibility { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("discussionsDisabled")]
        public bool? DiscussionsDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("discussionsSorting")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutDatasetsSettingsResponseDiscussionsSortingJsonConverter))]
        public global::HuggingFace.PutDatasetsSettingsResponseDiscussionsSorting? DiscussionsSorting { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gated")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.AnyOfJsonConverter<bool?, global::HuggingFace.PutDatasetsSettingsResponseGated?>))]
        public global::HuggingFace.AnyOf<bool?, global::HuggingFace.PutDatasetsSettingsResponseGated?>? Gated { get; set; }

        /// <summary>
        /// If true, members of the owning org (except admins) must also go through the gated access-request flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgMembersGated")]
        public bool? OrgMembersGated { get; set; }

        /// <summary>
        /// What Hugging Face shares with the repo authors when a user requests access. Defaults to the username and email.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedProfileSharing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.AnyOfJsonConverter<global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant2>))]
        public global::HuggingFace.AnyOf<global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant2>? GatedProfileSharing { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedNotificationsEmail")]
        public string? GatedNotificationsEmail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gatedNotificationsMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PutDatasetsSettingsResponseGatedNotificationsModeJsonConverter))]
        public global::HuggingFace.PutDatasetsSettingsResponseGatedNotificationsMode? GatedNotificationsMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutDatasetsSettingsResponse" /> class.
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
        public PutDatasetsSettingsResponse(
            bool? @private,
            global::HuggingFace.PutDatasetsSettingsResponseVisibility? visibility,
            bool? discussionsDisabled,
            global::HuggingFace.PutDatasetsSettingsResponseDiscussionsSorting? discussionsSorting,
            global::HuggingFace.AnyOf<bool?, global::HuggingFace.PutDatasetsSettingsResponseGated?>? gated,
            bool? orgMembersGated,
            global::HuggingFace.AnyOf<global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant1, global::HuggingFace.PutDatasetsSettingsResponseGatedProfileSharingVariant2>? gatedProfileSharing,
            string? gatedNotificationsEmail,
            global::HuggingFace.PutDatasetsSettingsResponseGatedNotificationsMode? gatedNotificationsMode)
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
        /// Initializes a new instance of the <see cref="PutDatasetsSettingsResponse" /> class.
        /// </summary>
        public PutDatasetsSettingsResponse()
        {
        }

    }
}