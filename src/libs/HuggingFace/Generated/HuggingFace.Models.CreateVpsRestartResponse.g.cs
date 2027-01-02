
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRestartResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// RFC 3339 date
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsRestartResponseOwner Owner { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsRestartResponseCreatedBy CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flavor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Flavor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dockerImage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DockerImage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Labels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sshPublicKeys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SshPublicKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initScript")]
        public string? InitScript { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keepPublicIp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool KeepPublicIp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disk")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsRestartResponseDisk Disk { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsRestartResponseStatus Status { get; set; }

        /// <summary>
        /// Accepted settings worth a second look, e.g. a small auto-grow step
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="createdAt">
        /// RFC 3339 date
        /// </param>
        /// <param name="owner"></param>
        /// <param name="createdBy"></param>
        /// <param name="flavor"></param>
        /// <param name="dockerImage"></param>
        /// <param name="labels"></param>
        /// <param name="sshPublicKeys"></param>
        /// <param name="keepPublicIp"></param>
        /// <param name="disk"></param>
        /// <param name="status"></param>
        /// <param name="warnings">
        /// Accepted settings worth a second look, e.g. a small auto-grow step
        /// </param>
        /// <param name="name"></param>
        /// <param name="initScript"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRestartResponse(
            string id,
            string createdAt,
            global::HuggingFace.CreateVpsRestartResponseOwner owner,
            global::HuggingFace.CreateVpsRestartResponseCreatedBy createdBy,
            string flavor,
            string dockerImage,
            global::System.Collections.Generic.Dictionary<string, string> labels,
            global::System.Collections.Generic.IList<string> sshPublicKeys,
            bool keepPublicIp,
            global::HuggingFace.CreateVpsRestartResponseDisk disk,
            global::HuggingFace.CreateVpsRestartResponseStatus status,
            global::System.Collections.Generic.IList<string> warnings,
            string? name,
            string? initScript)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.Owner = owner ?? throw new global::System.ArgumentNullException(nameof(owner));
            this.CreatedBy = createdBy ?? throw new global::System.ArgumentNullException(nameof(createdBy));
            this.Name = name;
            this.Flavor = flavor ?? throw new global::System.ArgumentNullException(nameof(flavor));
            this.DockerImage = dockerImage ?? throw new global::System.ArgumentNullException(nameof(dockerImage));
            this.Labels = labels ?? throw new global::System.ArgumentNullException(nameof(labels));
            this.SshPublicKeys = sshPublicKeys ?? throw new global::System.ArgumentNullException(nameof(sshPublicKeys));
            this.InitScript = initScript;
            this.KeepPublicIp = keepPublicIp;
            this.Disk = disk ?? throw new global::System.ArgumentNullException(nameof(disk));
            this.Status = status ?? throw new global::System.ArgumentNullException(nameof(status));
            this.Warnings = warnings ?? throw new global::System.ArgumentNullException(nameof(warnings));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRestartResponse" /> class.
        /// </summary>
        public CreateVpsRestartResponse()
        {
        }

    }
}