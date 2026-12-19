#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// OAuth app approvals<br/>
        /// List the organization's OAuth app requests and decisions, newest first.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cursor">
        /// Pagination cursor from the `Link` header
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItem>> GetOrganizationsByNameSettingsOauthAppsAsync(
            string name,
            string? cursor = default,
            int? limit = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// OAuth app approvals<br/>
        /// List the organization's OAuth app requests and decisions, newest first.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cursor">
        /// Pagination cursor from the `Link` header
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::HuggingFace.GetOrganizationsSettingsOauthAppsResponseItem>>> GetOrganizationsByNameSettingsOauthAppsAsResponseAsync(
            string name,
            string? cursor = default,
            int? limit = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}