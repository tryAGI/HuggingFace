
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetWhoamiV2ResponseAuth
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accessToken")]
        public global::HuggingFace.GetWhoamiV2ResponseAuthAccessToken? AccessToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource")]
        public global::HuggingFace.GetWhoamiV2ResponseAuthResource? Resource { get; set; }

        /// <summary>
        /// The agent the OAuth token acts as, on behalf of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::HuggingFace.GetWhoamiV2ResponseAuthAgent? Agent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWhoamiV2ResponseAuth" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="accessToken"></param>
        /// <param name="expiresAt"></param>
        /// <param name="resource"></param>
        /// <param name="agent">
        /// The agent the OAuth token acts as, on behalf of the user
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetWhoamiV2ResponseAuth(
            string type,
            global::HuggingFace.GetWhoamiV2ResponseAuthAccessToken? accessToken,
            global::System.DateTime? expiresAt,
            global::HuggingFace.GetWhoamiV2ResponseAuthResource? resource,
            global::HuggingFace.GetWhoamiV2ResponseAuthAgent? agent)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.AccessToken = accessToken;
            this.ExpiresAt = expiresAt;
            this.Resource = resource;
            this.Agent = agent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWhoamiV2ResponseAuth" /> class.
        /// </summary>
        public GetWhoamiV2ResponseAuth()
        {
        }

    }
}