
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRestartResponseDisk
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
        public required global::HuggingFace.CreateVpsRestartResponseDiskPerformance Performance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoGrow")]
        public global::HuggingFace.CreateVpsRestartResponseDiskAutoGrow? AutoGrow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDisk" /> class.
        /// </summary>
        /// <param name="sizeGb"></param>
        /// <param name="performance"></param>
        /// <param name="autoGrow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRestartResponseDisk(
            double sizeGb,
            global::HuggingFace.CreateVpsRestartResponseDiskPerformance performance,
            global::HuggingFace.CreateVpsRestartResponseDiskAutoGrow? autoGrow)
        {
            this.SizeGb = sizeGb;
            this.Performance = performance ?? throw new global::System.ArgumentNullException(nameof(performance));
            this.AutoGrow = autoGrow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDisk" /> class.
        /// </summary>
        public CreateVpsRestartResponseDisk()
        {
        }

    }
}