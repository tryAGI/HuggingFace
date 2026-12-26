
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// Revoke an OAuth token as per https://datatracker.ietf.org/doc/html/rfc7009#section-2.1
    /// </summary>
    public sealed partial class CreateOauthRevokeRequest
    {
        /// <summary>
        /// The OAuth access token or refresh token to revoke
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Token { get; set; }

        /// <summary>
        /// Optional hint about the token type ("access_token" or "refresh_token")
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type_hint")]
        public string? TokenTypeHint { get; set; }

        /// <summary>
        /// OAuth client ID (required unless using Basic auth)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        public string? ClientId { get; set; }

        /// <summary>
        /// OAuth client secret for client_secret_post authentication
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthRevokeRequest" /> class.
        /// </summary>
        /// <param name="token">
        /// The OAuth access token or refresh token to revoke
        /// </param>
        /// <param name="tokenTypeHint">
        /// Optional hint about the token type ("access_token" or "refresh_token")
        /// </param>
        /// <param name="clientId">
        /// OAuth client ID (required unless using Basic auth)
        /// </param>
        /// <param name="clientSecret">
        /// OAuth client secret for client_secret_post authentication
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOauthRevokeRequest(
            string token,
            string? tokenTypeHint,
            string? clientId,
            string? clientSecret)
        {
            this.Token = token ?? throw new global::System.ArgumentNullException(nameof(token));
            this.TokenTypeHint = tokenTypeHint;
            this.ClientId = clientId;
            this.ClientSecret = clientSecret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthRevokeRequest" /> class.
        /// </summary>
        public CreateOauthRevokeRequest()
        {
        }

    }
}