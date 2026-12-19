
#nullable enable

namespace HuggingFace
{
    /// <summary>
    /// A disk size or performance change not applied yet, or refused
    /// </summary>
    public sealed partial class CreateVpsStopResponseStatusDiskChange
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.CreateVpsStopResponseStatusDiskChangeStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsStopResponseStatusDiskChangeState State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsStopResponseStatusDiskChange" /> class.
        /// </summary>
        /// <param name="state"></param>
        /// <param name="message"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsStopResponseStatusDiskChange(
            global::HuggingFace.CreateVpsStopResponseStatusDiskChangeState state,
            string message)
        {
            this.State = state;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsStopResponseStatusDiskChange" /> class.
        /// </summary>
        public CreateVpsStopResponseStatusDiskChange()
        {
        }

    }
}