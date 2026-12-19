
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRequestDisk
    {
        /// <summary>
        /// Rounded up to a whole GiB
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeGb")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SizeGb { get; set; }

        /// <summary>
        /// A disk performance tier, from `GET /api/vps/disk-performances`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("performance")]
        public string? Performance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoGrow")]
        public global::HuggingFace.CreateVpsRequestDiskAutoGrow? AutoGrow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRequestDisk" /> class.
        /// </summary>
        /// <param name="sizeGb">
        /// Rounded up to a whole GiB
        /// </param>
        /// <param name="performance">
        /// A disk performance tier, from `GET /api/vps/disk-performances`
        /// </param>
        /// <param name="autoGrow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRequestDisk(
            double sizeGb,
            string? performance,
            global::HuggingFace.CreateVpsRequestDiskAutoGrow? autoGrow)
        {
            this.SizeGb = sizeGb;
            this.Performance = performance;
            this.AutoGrow = autoGrow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRequestDisk" /> class.
        /// </summary>
        public CreateVpsRequestDisk()
        {
        }

    }
}