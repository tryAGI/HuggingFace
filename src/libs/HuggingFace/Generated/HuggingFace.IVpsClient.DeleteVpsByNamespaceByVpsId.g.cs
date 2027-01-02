#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Delete a VPS<br/>
        /// Delete a VPS with its disk and its public IP
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteVpsByNamespaceByVpsIdAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a VPS<br/>
        /// Delete a VPS with its disk and its public IP
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse> DeleteVpsByNamespaceByVpsIdAsResponseAsync(
            string @namespace,
            string vpsId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}