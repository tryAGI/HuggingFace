#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Approve OAuth app<br/>
        /// Approve the OAuth app. Members who picked the organization when they authorized the app get their rights there on their next request, without authorizing it again.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="appId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateOrganizationsByNameSettingsOauthAppsByAppIdApproveAsync(
            string name,
            string appId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Approve OAuth app<br/>
        /// Approve the OAuth app. Members who picked the organization when they authorized the app get their rights there on their next request, without authorizing it again.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="appId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse> CreateOrganizationsByNameSettingsOauthAppsByAppIdApproveAsResponseAsync(
            string name,
            string appId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}