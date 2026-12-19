
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVpsRequest
    {
        /// <summary>
        /// Hardware flavor, from `GET /api/vps/hardware`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flavor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Flavor { get; set; }

        /// <summary>
        /// Docker image the VPS boots from, e.g. `ubuntu:24.04`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dockerImage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DockerImage { get; set; }

        /// <summary>
        /// Free text, not unique within the namespace
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// OpenSSH public keys allowed to log in as root. When empty, users with write access to the namespace log in with their Hub SSH keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sshPublicKeys")]
        public global::System.Collections.Generic.IList<string>? SshPublicKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disk")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HuggingFace.CreateVpsRequestDisk Disk { get; set; }

        /// <summary>
        /// Shell script of at most 16 KiB run once as root at the first boot. Stored in clear: no secrets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initScript")]
        public string? InitScript { get; set; }

        /// <summary>
        /// Keep the public IP while the VPS is stopped (billed) instead of releasing it
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keepPublicIp")]
        public bool? KeepPublicIp { get; set; }

        /// <summary>
        /// At most 20 labels of the VPS as key-value pairs, with the same rules as the labels of a job
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRequest" /> class.
        /// </summary>
        /// <param name="flavor">
        /// Hardware flavor, from `GET /api/vps/hardware`
        /// </param>
        /// <param name="dockerImage">
        /// Docker image the VPS boots from, e.g. `ubuntu:24.04`
        /// </param>
        /// <param name="disk"></param>
        /// <param name="name">
        /// Free text, not unique within the namespace
        /// </param>
        /// <param name="sshPublicKeys">
        /// OpenSSH public keys allowed to log in as root. When empty, users with write access to the namespace log in with their Hub SSH keys.
        /// </param>
        /// <param name="initScript">
        /// Shell script of at most 16 KiB run once as root at the first boot. Stored in clear: no secrets.
        /// </param>
        /// <param name="keepPublicIp">
        /// Keep the public IP while the VPS is stopped (billed) instead of releasing it
        /// </param>
        /// <param name="labels">
        /// At most 20 labels of the VPS as key-value pairs, with the same rules as the labels of a job
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVpsRequest(
            string flavor,
            string dockerImage,
            global::HuggingFace.CreateVpsRequestDisk disk,
            string? name,
            global::System.Collections.Generic.IList<string>? sshPublicKeys,
            string? initScript,
            bool? keepPublicIp,
            global::System.Collections.Generic.Dictionary<string, string>? labels)
        {
            this.Flavor = flavor ?? throw new global::System.ArgumentNullException(nameof(flavor));
            this.DockerImage = dockerImage ?? throw new global::System.ArgumentNullException(nameof(dockerImage));
            this.Name = name;
            this.SshPublicKeys = sshPublicKeys;
            this.Disk = disk ?? throw new global::System.ArgumentNullException(nameof(disk));
            this.InitScript = initScript;
            this.KeepPublicIp = keepPublicIp;
            this.Labels = labels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVpsRequest" /> class.
        /// </summary>
        public CreateVpsRequest()
        {
        }

    }
}