#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Stop a VPS<br/>
        /// Stop a running VPS. Its disk is kept, and billed, until it is deleted.
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateVpsStopResponse> CreateVpsByNamespaceByVpsIdStopAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop a VPS<br/>
        /// Stop a running VPS. Its disk is kept, and billed, until it is deleted.
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateVpsStopResponse>> CreateVpsByNamespaceByVpsIdStopAsResponseAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}