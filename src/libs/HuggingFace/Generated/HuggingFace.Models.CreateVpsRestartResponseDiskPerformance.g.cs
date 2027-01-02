
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRestartResponseDiskPerformance
    {
        /// <summary>
        /// `null` for custom IOPS and throughput
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public string? Tier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("iops")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Iops { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("throughputMBps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ThroughputMBps { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDiskPerformance" /> class.
        /// </summary>
        /// <param name="iops"></param>
        /// <param name="throughputMBps"></param>
        /// <param name="tier">
        /// `null` for custom IOPS and throughput
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRestartResponseDiskPerformance(
            double iops,
            double throughputMBps,
            string? tier)
        {
            this.Tier = tier;
            this.Iops = iops;
            this.ThroughputMBps = throughputMBps;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponseDiskPerformance" /> class.
        /// </summary>
        public CreateVpsRestartResponseDiskPerformance()
        {
        }

    }
}