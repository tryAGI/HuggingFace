
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutSettingsMcpResponseSpaceTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutSettingsMcpResponseSpaceTool" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="disabled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutSettingsMcpResponseSpaceTool(
            string id,
            bool? disabled)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Disabled = disabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutSettingsMcpResponseSpaceTool" /> class.
        /// </summary>
        public PutSettingsMcpResponseSpaceTool()
        {
        }

    }
}