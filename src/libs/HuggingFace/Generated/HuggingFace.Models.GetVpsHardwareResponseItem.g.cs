
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetVpsHardwareResponseItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpu")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Cpu { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memoryGb")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MemoryGb { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accelerator")]
        public global::HuggingFace.GetVpsHardwareResponseItemAccelerator? Accelerator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsHardwareResponseItem" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cpu"></param>
        /// <param name="memoryGb"></param>
        /// <param name="accelerator"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVpsHardwareResponseItem(
            string name,
            double cpu,
            double memoryGb,
            global::HuggingFace.GetVpsHardwareResponseItemAccelerator? accelerator)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Cpu = cpu;
            this.MemoryGb = memoryGb;
            this.Accelerator = accelerator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsHardwareResponseItem" /> class.
        /// </summary>
        public GetVpsHardwareResponseItem()
        {
        }

    }
}