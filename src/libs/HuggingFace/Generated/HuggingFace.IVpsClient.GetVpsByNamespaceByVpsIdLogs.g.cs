#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Get VPS logs<br/>
        /// Get the logs of a VPS as a paginated JSON array, or stream them with server-sent events when the request has `Accept: text/event-stream`.
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="level">
        /// Filter by log level
        /// </param>
        /// <param name="search">
        /// Case-insensitive substring search on the log line
        /// </param>
        /// <param name="since">
        /// Lower bound of the time window, inclusive (RFC 3339)
        /// </param>
        /// <param name="until">
        /// Upper bound of the time window, inclusive (RFC 3339). JSON only.
        /// </param>
        /// <param name="order">
        /// JSON only
        /// </param>
        /// <param name="limit">
        /// JSON only
        /// </param>
        /// <param name="tail">
        /// Maximum number of recent lines to send first. Stream only.
        /// </param>
        /// <param name="lineMaxLength"></param>
        /// <param name="cursor">
        /// Pagination cursor, from a link of a previous response's `Link` header. Other filters are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.GetVpsLogsResponseItem>> GetVpsByNamespaceByVpsIdLogsAsync(
            string @namespace,
            string vpsId,
            string? level = default,
            string? search = default,
            string? since = default,
            string? until = default,
            global::HuggingFace.GetVpsLogsOrder? order = default,
            int? limit = default,
            int? tail = default,
            int? lineMaxLength = default,
            string? cursor = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get VPS logs<br/>
        /// Get the logs of a VPS as a paginated JSON array, or stream them with server-sent events when the request has `Accept: text/event-stream`.
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="level">
        /// Filter by log level
        /// </param>
        /// <param name="search">
        /// Case-insensitive substring search on the log line
        /// </param>
        /// <param name="since">
        /// Lower bound of the time window, inclusive (RFC 3339)
        /// </param>
        /// <param name="until">
        /// Upper bound of the time window, inclusive (RFC 3339). JSON only.
        /// </param>
        /// <param name="order">
        /// JSON only
        /// </param>
        /// <param name="limit">
        /// JSON only
        /// </param>
        /// <param name="tail">
        /// Maximum number of recent lines to send first. Stream only.
        /// </param>
        /// <param name="lineMaxLength"></param>
        /// <param name="cursor">
        /// Pagination cursor, from a link of a previous response's `Link` header. Other filters are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::HuggingFace.GetVpsLogsResponseItem>>> GetVpsByNamespaceByVpsIdLogsAsResponseAsync(
            string @namespace,
            string vpsId,
            string? level = default,
            string? search = default,
            string? since = default,
            string? until = default,
            global::HuggingFace.GetVpsLogsOrder? order = default,
            int? limit = default,
            int? tail = default,
            int? lineMaxLength = default,
            string? cursor = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}