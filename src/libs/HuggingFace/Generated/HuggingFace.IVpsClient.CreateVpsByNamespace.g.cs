#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Create a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateVpsResponse> CreateVpsByNamespaceAsync(
            string @namespace,

            global::HuggingFace.CreateVpsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateVpsResponse>> CreateVpsByNamespaceAsResponseAsync(
            string @namespace,

            global::HuggingFace.CreateVpsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="flavor">
        /// Hardware flavor, from `GET /api/vps/hardware`
        /// </param>
        /// <param name="dockerImage">
        /// Docker image the VPS boots from, e.g. `ubuntu:24.04`
        /// </param>
        /// <param name="name">
        /// Free text, not unique within the namespace
        /// </param>
        /// <param name="sshPublicKeys">
        /// OpenSSH public keys allowed to log in as root. When empty, users with write access to the namespace log in with their Hub SSH keys.
        /// </param>
        /// <param name="disk"></param>
        /// <param name="initScript">
        /// Shell script of at most 16 KiB run once as root at the first boot. Stored in clear: no secrets.
        /// </param>
        /// <param name="keepPublicIp">
        /// Keep the public IP while the VPS is stopped (billed) instead of releasing it
        /// </param>
        /// <param name="labels">
        /// At most 20 labels of the VPS as key-value pairs, with the same rules as the labels of a job
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateVpsResponse> CreateVpsByNamespaceAsync(
            string @namespace,
            string flavor,
            string dockerImage,
            global::HuggingFace.CreateVpsRequestDisk disk,
            string? name = default,
            global::System.Collections.Generic.IList<string>? sshPublicKeys = default,
            string? initScript = default,
            bool? keepPublicIp = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}