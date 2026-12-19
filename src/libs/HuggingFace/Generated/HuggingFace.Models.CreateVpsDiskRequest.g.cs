
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsDiskRequest
    {
        /// <summary>
        /// New disk size, rounded up to a whole GiB: a disk can only grow
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeGb")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SizeGb { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsDiskRequest" /> class.
        /// </summary>
        /// <param name="sizeGb">
        /// New disk size, rounded up to a whole GiB: a disk can only grow
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsDiskRequest(
            double sizeGb)
        {
            this.SizeGb = sizeGb;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsDiskRequest" /> class.
        /// </summary>
        public CreateVpsDiskRequest()
        {
        }

    }
}