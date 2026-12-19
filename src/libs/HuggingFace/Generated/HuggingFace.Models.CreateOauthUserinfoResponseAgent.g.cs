
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// The agent the OAuth token acts as, on behalf of the user
    /// </summary>
    public sealed partial class CreateOauthUserinfoResponseAgent
    {
        /// <summary>
        /// ID of the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sub")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sub { get; set; }

        /// <summary>
        /// Full name of the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Username of the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preferred_username")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PreferredUsername { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthUserinfoResponseAgent" /> class.
        /// </summary>
        /// <param name="sub">
        /// ID of the agent
        /// </param>
        /// <param name="name">
        /// Full name of the agent
        /// </param>
        /// <param name="preferredUsername">
        /// Username of the agent
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOauthUserinfoResponseAgent(
            string sub,
            string name,
            string preferredUsername)
        {
            this.Sub = sub ?? throw new global::System.ArgumentNullException(nameof(sub));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.PreferredUsername = preferredUsername ?? throw new global::System.ArgumentNullException(nameof(preferredUsername));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthUserinfoResponseAgent" /> class.
        /// </summary>
        public CreateOauthUserinfoResponseAgent()
        {
        }

    }
}