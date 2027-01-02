#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Deny OAuth app<br/>
        /// Deny the OAuth app. Its tokens lose their rights in the organization on the next request and keep working everywhere else.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="appId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateOrganizationsByNameSettingsOauthAppsByAppIdDenyAsync(
            string name,
            string appId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deny OAuth app<br/>
        /// Deny the OAuth app. Its tokens lose their rights in the organization on the next request and keep working everywhere else.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="appId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse> CreateOrganizationsByNameSettingsOauthAppsByAppIdDenyAsResponseAsync(
            string name,
            string appId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}