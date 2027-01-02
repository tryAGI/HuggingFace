
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateOauthUserinfoResponse
    {
        /// <summary>
        /// ID of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sub")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sub { get; set; }

        /// <summary>
        /// Full name of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Username of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preferred_username")]
        public string? PreferredUsername { get; set; }

        /// <summary>
        /// Profile URL of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("profile")]
        public string? Profile { get; set; }

        /// <summary>
        /// Avatar URL of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("picture")]
        public string? Picture { get; set; }

        /// <summary>
        /// Website of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>
        /// Email of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Whether the email is verified
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_verified")]
        public bool? EmailVerified { get; set; }

        /// <summary>
        /// The user's hardware items, if the `profile` scope is granted and the user did not set them as private
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hardwareItems")]
        public global::System.Collections.Generic.IList<global::HuggingFace.CreateOauthUserinfoResponseHardwareItem>? HardwareItems { get; set; }

        /// <summary>
        /// Whether the user is a Pro user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isPro")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPro { get; set; }

        /// <summary>
        /// The agent the OAuth token acts as, on behalf of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::HuggingFace.CreateOauthUserinfoResponseAgent? Agent { get; set; }

        /// <summary>
        /// Whether the user has access to billing. You should check `canPay` first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("canPay")]
        public bool? CanPay { get; set; }

        /// <summary>
        /// Whether the user is on prepaid or postpaid billing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.CreateOauthUserinfoResponseBillingModeJsonConverter))]
        public global::HuggingFace.CreateOauthUserinfoResponseBillingMode? BillingMode { get; set; }

        /// <summary>
        /// Names of the organizations the user belongs to, as a list of strings for OIDC clients syncing groups from a claim
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Groups { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HuggingFace.CreateOauthUserinfoResponseOrg> Orgs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthUserinfoResponse" /> class.
        /// </summary>
        /// <param name="sub">
        /// ID of the user
        /// </param>
        /// <param name="isPro">
        /// Whether the user is a Pro user
        /// </param>
        /// <param name="groups">
        /// Names of the organizations the user belongs to, as a list of strings for OIDC clients syncing groups from a claim
        /// </param>
        /// <param name="orgs"></param>
        /// <param name="name">
        /// Full name of the user
        /// </param>
        /// <param name="preferredUsername">
        /// Username of the user
        /// </param>
        /// <param name="profile">
        /// Profile URL of the user
        /// </param>
        /// <param name="picture">
        /// Avatar URL of the user
        /// </param>
        /// <param name="website">
        /// Website of the user
        /// </param>
        /// <param name="email">
        /// Email of the user
        /// </param>
        /// <param name="emailVerified">
        /// Whether the email is verified
        /// </param>
        /// <param name="hardwareItems">
        /// The user's hardware items, if the `profile` scope is granted and the user did not set them as private
        /// </param>
        /// <param name="agent">
        /// The agent the OAuth token acts as, on behalf of the user
        /// </param>
        /// <param name="canPay">
        /// Whether the user has access to billing. You should check `canPay` first.
        /// </param>
        /// <param name="billingMode">
        /// Whether the user is on prepaid or postpaid billing
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOauthUserinfoResponse(
            string sub,
            bool isPro,
            global::System.Collections.Generic.IList<string> groups,
            global::System.Collections.Generic.IList<global::HuggingFace.CreateOauthUserinfoResponseOrg> orgs,
            string? name,
            string? preferredUsername,
            string? profile,
            string? picture,
            string? website,
            string? email,
            bool? emailVerified,
            global::System.Collections.Generic.IList<global::HuggingFace.CreateOauthUserinfoResponseHardwareItem>? hardwareItems,
            global::HuggingFace.CreateOauthUserinfoResponseAgent? agent,
            bool? canPay,
            global::HuggingFace.CreateOauthUserinfoResponseBillingMode? billingMode)
        {
            this.Sub = sub ?? throw new global::System.ArgumentNullException(nameof(sub));
            this.Name = name;
            this.PreferredUsername = preferredUsername;
            this.Profile = profile;
            this.Picture = picture;
            this.Website = website;
            this.Email = email;
            this.EmailVerified = emailVerified;
            this.HardwareItems = hardwareItems;
            this.IsPro = isPro;
            this.Agent = agent;
            this.CanPay = canPay;
            this.BillingMode = billingMode;
            this.Groups = groups ?? throw new global::System.ArgumentNullException(nameof(groups));
            this.Orgs = orgs ?? throw new global::System.ArgumentNullException(nameof(orgs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOauthUserinfoResponse" /> class.
        /// </summary>
        public CreateOauthUserinfoResponse()
        {
        }

    }
}