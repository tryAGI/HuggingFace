
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchVpsRequest
    {
        /// <summary>
        /// `null` clears the name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Replaces all the labels; an empty object clears them
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keepPublicIp")]
        public bool? KeepPublicIp { get; set; }

        /// <summary>
        /// `null` turns auto-grow off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoGrow")]
        public global::HuggingFace.PatchVpsRequestAutoGrow? AutoGrow { get; set; }

        /// <summary>
        /// Changes the disk performance live
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("diskPerformance")]
        public string? DiskPerformance { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchVpsRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// `null` clears the name
        /// </param>
        /// <param name="labels">
        /// Replaces all the labels; an empty object clears them
        /// </param>
        /// <param name="keepPublicIp"></param>
        /// <param name="autoGrow">
        /// `null` turns auto-grow off
        /// </param>
        /// <param name="diskPerformance">
        /// Changes the disk performance live
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchVpsRequest(
            string? name,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            bool? keepPublicIp,
            global::HuggingFace.PatchVpsRequestAutoGrow? autoGrow,
            string? diskPerformance)
        {
            this.Name = name;
            this.Labels = labels;
            this.KeepPublicIp = keepPublicIp;
            this.AutoGrow = autoGrow;
            this.DiskPerformance = diskPerformance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchVpsRequest" /> class.
        /// </summary>
        public PatchVpsRequest()
        {
        }

    }
}