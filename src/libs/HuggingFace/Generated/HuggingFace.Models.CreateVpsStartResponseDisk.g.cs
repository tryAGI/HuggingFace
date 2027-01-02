
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsStartResponseDisk
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeGb")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SizeGb { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("performance")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsStartResponseDiskPerformance Performance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoGrow")]
        public global::HuggingFace.CreateVpsStartResponseDiskAutoGrow? AutoGrow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsStartResponseDisk" /> class.
        /// </summary>
        /// <param name="sizeGb"></param>
        /// <param name="performance"></param>
        /// <param name="autoGrow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsStartResponseDisk(
            double sizeGb,
            global::HuggingFace.CreateVpsStartResponseDiskPerformance performance,
            global::HuggingFace.CreateVpsStartResponseDiskAutoGrow? autoGrow)
        {
            this.SizeGb = sizeGb;
            this.Performance = performance ?? throw new global::System.ArgumentNullException(nameof(performance));
            this.AutoGrow = autoGrow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsStartResponseDisk" /> class.
        /// </summary>
        public CreateVpsStartResponseDisk()
        {
        }

    }
}