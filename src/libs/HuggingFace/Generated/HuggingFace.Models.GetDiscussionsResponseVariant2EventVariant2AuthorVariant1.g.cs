
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDiscussionsResponseVariant2EventVariant2AuthorVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isOwner")]
        public bool? IsOwner { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isOrgMember")]
        public bool? IsOrgMember { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isBlockedByMe")]
        public bool? IsBlockedByMe { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oauthApp")]
        public global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1OauthApp? OauthApp { get; set; }

        /// <summary>
        /// The agent of the author that wrote the event, shown as "&lt;agent&gt;, agent of &lt;author&gt;"
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1Agent? Agent { get; set; }

        /// <summary>
        /// A hex string of 24 characters representing an ObjectId.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatarUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AvatarUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fullname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Fullname { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isHf")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsHf { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isHfAdmin")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsHfAdmin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isMod")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsMod { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("followerCount")]
        public double? FollowerCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"org"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "org";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1PlanJsonConverter))]
        public global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1Plan? Plan { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isUserFollowing")]
        public bool? IsUserFollowing { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDiscussionsResponseVariant2EventVariant2AuthorVariant1" /> class.
        /// </summary>
        /// <param name="id">
        /// A hex string of 24 characters representing an ObjectId.
        /// </param>
        /// <param name="avatarUrl"></param>
        /// <param name="fullname"></param>
        /// <param name="name"></param>
        /// <param name="isHf"></param>
        /// <param name="isHfAdmin"></param>
        /// <param name="isMod"></param>
        /// <param name="isOwner"></param>
        /// <param name="isOrgMember"></param>
        /// <param name="isBlockedByMe"></param>
        /// <param name="oauthApp"></param>
        /// <param name="agent">
        /// The agent of the author that wrote the event, shown as "&lt;agent&gt;, agent of &lt;author&gt;"
        /// </param>
        /// <param name="followerCount"></param>
        /// <param name="plan"></param>
        /// <param name="isUserFollowing"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDiscussionsResponseVariant2EventVariant2AuthorVariant1(
            string id,
            string avatarUrl,
            string fullname,
            string name,
            bool isHf,
            bool isHfAdmin,
            bool isMod,
            bool? isOwner,
            bool? isOrgMember,
            bool? isBlockedByMe,
            global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1OauthApp? oauthApp,
            global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1Agent? agent,
            double? followerCount,
            global::HuggingFace.GetDiscussionsResponseVariant2EventVariant2AuthorVariant1Plan? plan,
            bool? isUserFollowing,
            string type = "org")
        {
            this.IsOwner = isOwner;
            this.IsOrgMember = isOrgMember;
            this.IsBlockedByMe = isBlockedByMe;
            this.OauthApp = oauthApp;
            this.Agent = agent;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.AvatarUrl = avatarUrl ?? throw new global::System.ArgumentNullException(nameof(avatarUrl));
            this.Fullname = fullname ?? throw new global::System.ArgumentNullException(nameof(fullname));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.IsHf = isHf;
            this.IsHfAdmin = isHfAdmin;
            this.IsMod = isMod;
            this.FollowerCount = followerCount;
            this.Type = type;
            this.Plan = plan;
            this.IsUserFollowing = isUserFollowing;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDiscussionsResponseVariant2EventVariant2AuthorVariant1" /> class.
        /// </summary>
        public GetDiscussionsResponseVariant2EventVariant2AuthorVariant1()
        {
        }

    }
}