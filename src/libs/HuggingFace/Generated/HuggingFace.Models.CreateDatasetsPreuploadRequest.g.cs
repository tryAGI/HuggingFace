
#nullable enable

namespace HuggingFace
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDatasetsPreuploadRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::HuggingFace.CreateDatasetsPreuploadRequestFile> Files { get; set; }

        /// <summary>
        /// Provide this parameter if you plan to modify `.gitattributes` yourself at the same time as uploading LFS files. Note that this is not needed if you solely rely on automatic LFS detection from HF: the commit endpoint will automatically edit the `.gitattributes` file to track the files passed to its `lfsFiles` param.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gitAttributes")]
        public string? GitAttributes { get; set; }

        /// <summary>
        /// Content of the .gitignore file for the revision. Optional, otherwise takes the existing content of `.gitignore` for the revision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gitIgnore")]
        public string? GitIgnore { get; set; }

        /// <summary>
        /// Set to true to receive `uploadMode: "xet"` for large files in Xet V2 repositories and commit them with `lfsFile` entries of `algo: "xet"`. Otherwise they get `uploadMode: "lfs"`, upload with Xet, and commit the sha256.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supportsXetUploadMode")]
        public bool? SupportsXetUploadMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDatasetsPreuploadRequest" /> class.
        /// </summary>
        /// <param name="files"></param>
        /// <param name="gitAttributes">
        /// Provide this parameter if you plan to modify `.gitattributes` yourself at the same time as uploading LFS files. Note that this is not needed if you solely rely on automatic LFS detection from HF: the commit endpoint will automatically edit the `.gitattributes` file to track the files passed to its `lfsFiles` param.
        /// </param>
        /// <param name="gitIgnore">
        /// Content of the .gitignore file for the revision. Optional, otherwise takes the existing content of `.gitignore` for the revision.
        /// </param>
        /// <param name="supportsXetUploadMode">
        /// Set to true to receive `uploadMode: "xet"` for large files in Xet V2 repositories and commit them with `lfsFile` entries of `algo: "xet"`. Otherwise they get `uploadMode: "lfs"`, upload with Xet, and commit the sha256.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDatasetsPreuploadRequest(
            global::System.Collections.Generic.IList<global::HuggingFace.CreateDatasetsPreuploadRequestFile> files,
            string? gitAttributes,
            string? gitIgnore,
            bool? supportsXetUploadMode)
        {
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            this.GitAttributes = gitAttributes;
            this.GitIgnore = gitIgnore;
            this.SupportsXetUploadMode = supportsXetUploadMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDatasetsPreuploadRequest" /> class.
        /// </summary>
        public CreateDatasetsPreuploadRequest()
        {
        }

    }
}