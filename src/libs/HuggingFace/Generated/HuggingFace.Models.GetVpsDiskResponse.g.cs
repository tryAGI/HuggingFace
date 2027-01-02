
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetVpsDiskResponse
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
        public required global::HuggingFace.GetVpsDiskResponsePerformance Performance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoGrow")]
        public global::HuggingFace.GetVpsDiskResponseAutoGrow? AutoGrow { get; set; }

        /// <summary>
        /// `null` until the VPS has run long enough to be measured
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::HuggingFace.GetVpsDiskResponseUsage? Usage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedPercent")]
        public double? UsedPercent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("change")]
        public global::HuggingFace.GetVpsDiskResponseChange? Change { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsDiskResponse" /> class.
        /// </summary>
        /// <param name="sizeGb"></param>
        /// <param name="performance"></param>
        /// <param name="autoGrow"></param>
        /// <param name="usage">
        /// `null` until the VPS has run long enough to be measured
        /// </param>
        /// <param name="usedPercent"></param>
        /// <param name="change"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVpsDiskResponse(
            double sizeGb,
            global::HuggingFace.GetVpsDiskResponsePerformance performance,
            global::HuggingFace.GetVpsDiskResponseAutoGrow? autoGrow,
            global::HuggingFace.GetVpsDiskResponseUsage? usage,
            double? usedPercent,
            global::HuggingFace.GetVpsDiskResponseChange? change)
        {
            this.SizeGb = sizeGb;
            this.Performance = performance ?? throw new global::System.ArgumentNullException(nameof(performance));
            this.AutoGrow = autoGrow;
            this.Usage = usage;
            this.UsedPercent = usedPercent;
            this.Change = change;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsDiskResponse" /> class.
        /// </summary>
        public GetVpsDiskResponse()
        {
        }

    }
}