
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// Trusted publisher
    /// </summary>
    public sealed partial class GetOrganizationsServiceAccountsTrustedPublishersResponseItem
    {
        /// <summary>
        /// A hex string of 24 characters representing an ObjectId.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuerUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IssuerUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claims")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Claims { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configuredBy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.OneOfJsonConverter<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant1, global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant2>))]
        public global::HuggingFace.OneOf<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant1, global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant2>? ConfiguredBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastUsedAt")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capabilities")]
        public global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemCapabilitie>? Capabilities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permissions")]
        public global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemPermission>? Permissions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled? Disabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsServiceAccountsTrustedPublishersResponseItem" /> class.
        /// </summary>
        /// <param name="id">
        /// A hex string of 24 characters representing an ObjectId.
        /// </param>
        /// <param name="issuerUrl"></param>
        /// <param name="claims"></param>
        /// <param name="createdAt"></param>
        /// <param name="configuredBy"></param>
        /// <param name="lastUsedAt"></param>
        /// <param name="capabilities"></param>
        /// <param name="permissions"></param>
        /// <param name="disabled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetOrganizationsServiceAccountsTrustedPublishersResponseItem(
            string id,
            string issuerUrl,
            object claims,
            global::System.DateTime createdAt,
            global::HuggingFace.OneOf<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant1, global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemConfiguredByVariant2>? configuredBy,
            global::System.DateTime? lastUsedAt,
            global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemCapabilitie>? capabilities,
            global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemPermission>? permissions,
            global::HuggingFace.GetOrganizationsServiceAccountsTrustedPublishersResponseItemDisabled? disabled)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.IssuerUrl = issuerUrl ?? throw new global::System.ArgumentNullException(nameof(issuerUrl));
            this.Claims = claims ?? throw new global::System.ArgumentNullException(nameof(claims));
            this.ConfiguredBy = configuredBy;
            this.CreatedAt = createdAt;
            this.LastUsedAt = lastUsedAt;
            this.Capabilities = capabilities;
            this.Permissions = permissions;
            this.Disabled = disabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrganizationsServiceAccountsTrustedPublishersResponseItem" /> class.
        /// </summary>
        public GetOrganizationsServiceAccountsTrustedPublishersResponseItem()
        {
        }

    }
}