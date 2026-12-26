
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// Initiate device authorization as per https://datatracker.ietf.org/doc/html/rfc8628#section-3.1
    /// </summary>
    public sealed partial class CreateOauthDeviceRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        /// Handle of one of the user's agents to preselect on the authorization page
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("login_hint")]
        public string? LoginHint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthDeviceRequest" /> class.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="scope"></param>
        /// <param name="loginHint">
        /// Handle of one of the user's agents to preselect on the authorization page
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOauthDeviceRequest(
            string clientId,
            string? scope,
            string? loginHint)
        {
            this.ClientId = clientId ?? throw new global::System.ArgumentNullException(nameof(clientId));
            this.Scope = scope;
            this.LoginHint = loginHint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthDeviceRequest" /> class.
        /// </summary>
        public CreateOauthDeviceRequest()
        {
        }

    }
}