
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchVpsResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HuggingFace.JsonConverters.PatchVpsResponseStatusStageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.PatchVpsResponseStatusStage Stage { get; set; }

        /// <summary>
        /// Why the VPS is not running, when known
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("publicIp")]
        public string? PublicIp { get; set; }

        /// <summary>
        /// Whether the VPS answers SSH on its public IP
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sshReady")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SshReady { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("diskChange")]
        public global::HuggingFace.PatchVpsResponseStatusDiskChange? DiskChange { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchVpsResponseStatus" /> class.
        /// </summary>
        /// <param name="stage"></param>
        /// <param name="sshReady">
        /// Whether the VPS answers SSH on its public IP
        /// </param>
        /// <param name="message">
        /// Why the VPS is not running, when known
        /// </param>
        /// <param name="publicIp"></param>
        /// <param name="diskChange"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchVpsResponseStatus(
            global::HuggingFace.PatchVpsResponseStatusStage stage,
            bool sshReady,
            string? message,
            string? publicIp,
            global::HuggingFace.PatchVpsResponseStatusDiskChange? diskChange)
        {
            this.Stage = stage;
            this.Message = message;
            this.PublicIp = publicIp;
            this.SshReady = sshReady;
            this.DiskChange = diskChange;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchVpsResponseStatus" /> class.
        /// </summary>
        public PatchVpsResponseStatus()
        {
        }

    }
}