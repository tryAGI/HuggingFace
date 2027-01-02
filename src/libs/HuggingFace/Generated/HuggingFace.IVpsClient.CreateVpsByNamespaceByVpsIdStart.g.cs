#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Start a VPS<br/>
        /// Start a stopped VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateVpsStartResponse> CreateVpsByNamespaceByVpsIdStartAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start a VPS<br/>
        /// Start a stopped VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateVpsStartResponse>> CreateVpsByNamespaceByVpsIdStartAsResponseAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}