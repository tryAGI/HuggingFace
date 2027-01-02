#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Approve member token<br/>
        /// Approve a member token's access to the organization. The token must have a pending or denied authorization request. The token id is the one displayed in the org token settings page or through the tokens listing API endpoint.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="tokenId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateOrganizationsByNameSettingsTokensByTokenIdApproveAsync(
            string name,
            string tokenId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Approve member token<br/>
        /// Approve a member token's access to the organization. The token must have a pending or denied authorization request. The token id is the one displayed in the org token settings page or through the tokens listing API endpoint.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="tokenId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse> CreateOrganizationsByNameSettingsTokensByTokenIdApproveAsResponseAsync(
            string name,
            string tokenId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}