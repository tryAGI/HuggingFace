#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// List VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor, from a link of a previous response's `Link` header. Other filters are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.GetVpsResponseItem>> GetVpsByNamespaceAsync(
            string @namespace,
            int? limit = default,
            string? cursor = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor, from a link of a previous response's `Link` header. Other filters are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::HuggingFace.GetVpsResponseItem>>> GetVpsByNamespaceAsResponseAsync(
            string @namespace,
            int? limit = default,
            string? cursor = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}