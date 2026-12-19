
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutSettingsMcpRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::System.Collections.Generic.IList<object>? Experimental { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spaceTools")]
        public global::System.Collections.Generic.IList<global::HuggingFace.PutSettingsMcpRequestSpaceTool>? SpaceTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutSettingsMcpRequest" /> class.
        /// </summary>
        /// <param name="experimental"></param>
        /// <param name="spaceTools"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutSettingsMcpRequest(
            global::System.Collections.Generic.IList<object>? experimental,
            global::System.Collections.Generic.IList<global::HuggingFace.PutSettingsMcpRequestSpaceTool>? spaceTools)
        {
            this.Experimental = experimental;
            this.SpaceTools = spaceTools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutSettingsMcpRequest" /> class.
        /// </summary>
        public PutSettingsMcpRequest()
        {
        }

    }
}