
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetVpsHardwareResponseItemAccelerator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Quantity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vramGb")]
        public double? VramGb { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsHardwareResponseItemAccelerator" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="quantity"></param>
        /// <param name="vramGb"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVpsHardwareResponseItemAccelerator(
            string model,
            double quantity,
            double? vramGb)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Quantity = quantity;
            this.VramGb = vramGb;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVpsHardwareResponseItemAccelerator" /> class.
        /// </summary>
        public GetVpsHardwareResponseItemAccelerator()
        {
        }

    }
}