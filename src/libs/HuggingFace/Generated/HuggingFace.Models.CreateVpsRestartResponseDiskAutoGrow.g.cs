
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRestartResponseDiskAutoGrow
    {
        /// <summary>
        /// Size the disk never grows past
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxSizeGb")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MaxSizeGb { get; set; }

        /// <summary>
        /// Size added each time; by default 25% of the disk, at least 10.74 GB (10 GiB)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stepGb")]
        public double? StepGb { get; set; }

        /// <summary>
        /// Usage that triggers a grow
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thresholdPercent")]
        public int? ThresholdPercent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDiskAutoGrow" /> class.
        /// </summary>
        /// <param name="maxSizeGb">
        /// Size the disk never grows past
        /// </param>
        /// <param name="stepGb">
        /// Size added each time; by default 25% of the disk, at least 10.74 GB (10 GiB)
        /// </param>
        /// <param name="thresholdPercent">
        /// Usage that triggers a grow
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRestartResponseDiskAutoGrow(
            double maxSizeGb,
            double? stepGb,
            int? thresholdPercent)
        {
            this.MaxSizeGb = maxSizeGb;
            this.StepGb = stepGb;
            this.ThresholdPercent = thresholdPercent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDiskAutoGrow" /> class.
        /// </summary>
        public CreateVpsRestartResponseDiskAutoGrow()
        {
        }

    }
}