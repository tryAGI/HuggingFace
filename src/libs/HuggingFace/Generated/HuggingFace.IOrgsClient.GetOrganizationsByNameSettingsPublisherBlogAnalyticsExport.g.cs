#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Export blog analytics<br/>
        /// Download the daily views of the organization's published blog posts over the last 90 days as a CSV file, with the columns `blogTitle,blogUrl,publishedAt,date,humanViews,humanVisitors,agentViews`.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetOrganizationsByNameSettingsPublisherBlogAnalyticsExportAsync(
            string name,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export blog analytics<br/>
        /// Download the daily views of the organization's published blog posts over the last 90 days as a CSV file, with the columns `blogTitle,blogUrl,publishedAt,date,humanViews,humanVisitors,agentViews`.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<string>> GetOrganizationsByNameSettingsPublisherBlogAnalyticsExportAsResponseAsync(
            string name,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}