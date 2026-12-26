
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetVpsDiskResponseUsage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedBytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UsedBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capacityBytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CapacityBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("measuredAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MeasuredAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsDiskResponseUsage" /> class.
        /// </summary>
        /// <param name="usedBytes"></param>
        /// <param name="capacityBytes"></param>
        /// <param name="measuredAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVpsDiskResponseUsage(
            double usedBytes,
            double capacityBytes,
            string measuredAt)
        {
            this.UsedBytes = usedBytes;
            this.CapacityBytes = capacityBytes;
            this.MeasuredAt = measuredAt ?? throw new global::System.ArgumentNullException(nameof(measuredAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsDiskResponseUsage" /> class.
        /// </summary>
        public GetVpsDiskResponseUsage()
        {
        }

    }
}