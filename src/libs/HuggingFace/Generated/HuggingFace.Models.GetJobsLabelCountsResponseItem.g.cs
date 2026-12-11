
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetJobsLabelCountsResponseItem
    {
        /// <summary>
        /// The label, formatted as 'key=value'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        /// The number of jobs with this label
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetJobsLabelCountsResponseItem" /> class.
        /// </summary>
        /// <param name="label">
        /// The label, formatted as 'key=value'
        /// </param>
        /// <param name="count">
        /// The number of jobs with this label
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetJobsLabelCountsResponseItem(
            string label,
            double count)
        {
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.Count = count;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetJobsLabelCountsResponseItem" /> class.
        /// </summary>
        public GetJobsLabelCountsResponseItem()
        {
        }

    }
}