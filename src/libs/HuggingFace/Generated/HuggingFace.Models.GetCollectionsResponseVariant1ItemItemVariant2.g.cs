
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetCollectionsResponseVariant1ItemItemVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Note? Note { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gallery")]
        public global::System.Collections.Generic.IList<string>? Gallery { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("author")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Author { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("downloads")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Downloads { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("availableInferenceProviders")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AvailableInferenceProvider> AvailableInferenceProviders { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isLikedByUser")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsLikedByUser { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastModified")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime LastModified { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("likes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Likes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pipeline_tag")]
        public string? PipelineTag { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Private { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"model"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoType")]
        public string RepoType { get; set; } = "model";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gated")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.AnyOfJsonConverter<bool?, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Gated?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.AnyOf<bool?, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Gated?> Gated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourceGroup")]
        public global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2ResourceGroup? ResourceGroup { get; set; }

        /// <summary>
        /// The agent that created the repository, while the repository remains under the agent's owner
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Agent? Agent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("numParameters")]
        public double? NumParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorData")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.OneOfJsonConverter<global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant1, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant2>))]
        public global::HuggingFace.OneOf<global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant1, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant2>? AuthorData { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("widgetOutputUrls")]
        public global::System.Collections.Generic.IList<string>? WidgetOutputUrls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isPreRelease")]
        public bool? IsPreRelease { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"model"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "model";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCollectionsResponseVariant1ItemItemVariant2" /> class.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="author"></param>
        /// <param name="downloads"></param>
        /// <param name="id"></param>
        /// <param name="availableInferenceProviders"></param>
        /// <param name="isLikedByUser"></param>
        /// <param name="lastModified"></param>
        /// <param name="likes"></param>
        /// <param name="private"></param>
        /// <param name="gated"></param>
        /// <param name="note"></param>
        /// <param name="gallery"></param>
        /// <param name="pipelineTag"></param>
        /// <param name="resourceGroup"></param>
        /// <param name="agent">
        /// The agent that created the repository, while the repository remains under the agent's owner
        /// </param>
        /// <param name="numParameters"></param>
        /// <param name="authorData"></param>
        /// <param name="widgetOutputUrls"></param>
        /// <param name="isPreRelease"></param>
        /// <param name="repoType"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetCollectionsResponseVariant1ItemItemVariant2(
            double position,
            string author,
            double downloads,
            string id,
            global::System.Collections.Generic.IList<global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AvailableInferenceProvider> availableInferenceProviders,
            bool isLikedByUser,
            global::System.DateTime lastModified,
            double likes,
            bool @private,
            global::HuggingFace.AnyOf<bool?, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Gated?> gated,
            global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Note? note,
            global::System.Collections.Generic.IList<string>? gallery,
            string? pipelineTag,
            global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2ResourceGroup? resourceGroup,
            global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2Agent? agent,
            double? numParameters,
            global::HuggingFace.OneOf<global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant1, global::HuggingFace.GetCollectionsResponseVariant1ItemItemVariant2AuthorDataVariant2>? authorData,
            global::System.Collections.Generic.IList<string>? widgetOutputUrls,
            bool? isPreRelease,
            string repoType = "model",
            string type = "model")
        {
            this.Note = note;
            this.Gallery = gallery;
            this.Position = position;
            this.Author = author ?? throw new global::System.ArgumentNullException(nameof(author));
            this.Downloads = downloads;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.AvailableInferenceProviders = availableInferenceProviders ?? throw new global::System.ArgumentNullException(nameof(availableInferenceProviders));
            this.IsLikedByUser = isLikedByUser;
            this.LastModified = lastModified;
            this.Likes = likes;
            this.PipelineTag = pipelineTag;
            this.Private = @private;
            this.RepoType = repoType;
            this.Gated = gated;
            this.ResourceGroup = resourceGroup;
            this.Agent = agent;
            this.NumParameters = numParameters;
            this.AuthorData = authorData;
            this.WidgetOutputUrls = widgetOutputUrls;
            this.IsPreRelease = isPreRelease;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCollectionsResponseVariant1ItemItemVariant2" /> class.
        /// </summary>
        public GetCollectionsResponseVariant1ItemItemVariant2()
        {
        }

    }
}