
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFinding
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("marker")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Marker { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel Level { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFinding" /> class.
        /// </summary>
        /// <param name="marker"></param>
        /// <param name="level"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFinding(
            string marker,
            global::HuggingFace.CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFindingLevel level)
        {
            this.Marker = marker ?? throw new global::System.ArgumentNullException(nameof(marker));
            this.Level = level;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFinding" /> class.
        /// </summary>
        public CreateModelsPathsInfoResponseItemSecurityFileStatusPickleImportScanChatTemplateFinding()
        {
        }

    }
}