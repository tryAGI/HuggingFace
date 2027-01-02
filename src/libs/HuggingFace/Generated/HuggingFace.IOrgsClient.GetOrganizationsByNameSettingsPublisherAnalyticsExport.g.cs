#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Export repo analytics<br/>
        /// Download the daily download counts of the organization's models and datasets as a CSV file, with the columns `repoType,repoName,total,timestamp,downloads`.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="publicOnly">
        /// Only include public repositories
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetOrganizationsByNameSettingsPublisherAnalyticsExportAsync(
            string name,
            string? publicOnly = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export repo analytics<br/>
        /// Download the daily download counts of the organization's models and datasets as a CSV file, with the columns `repoType,repoName,total,timestamp,downloads`.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="publicOnly">
        /// Only include public repositories
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<string>> GetOrganizationsByNameSettingsPublisherAnalyticsExportAsResponseAsync(
            string name,
            string? publicOnly = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}