#nullable enable

namespace HuggingFace
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// Update MCP settings<br/>
        /// Update the enabled experimental MCP features or Space tools for the current user
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.PutSettingsMcpResponse> PutSettingsMcpAsync(

            global::HuggingFace.PutSettingsMcpRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update MCP settings<br/>
        /// Update the enabled experimental MCP features or Space tools for the current user
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.PutSettingsMcpResponse>> PutSettingsMcpAsResponseAsync(

            global::HuggingFace.PutSettingsMcpRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update MCP settings<br/>
        /// Update the enabled experimental MCP features or Space tools for the current user
        /// </summary>
        /// <param name="experimental"></param>
        /// <param name="spaceTools"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.PutSettingsMcpResponse> PutSettingsMcpAsync(
            global::System.Collections.Generic.IList<object>? experimental = default,
            global::System.Collections.Generic.IList<global::HuggingFace.PutSettingsMcpRequestSpaceTool>? spaceTools = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}