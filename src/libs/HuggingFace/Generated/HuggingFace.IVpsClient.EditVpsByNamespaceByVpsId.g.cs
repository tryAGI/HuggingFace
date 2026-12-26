#nullable enable

namespace HuggingFace
{
    public partial interface IVpsClient
    {
        /// <summary>
        /// Update a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.PatchVpsResponse> EditVpsByNamespaceByVpsIdAsync(
            string @namespace,
            string vpsId,

            global::HuggingFace.PatchVpsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.PatchVpsResponse>> EditVpsByNamespaceByVpsIdAsResponseAsync(
            string @namespace,
            string vpsId,

            global::HuggingFace.PatchVpsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a VPS
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="vpsId"></param>
        /// <param name="name">
        /// `null` clears the name
        /// </param>
        /// <param name="labels">
        /// Replaces all the labels; an empty object clears them
        /// </param>
        /// <param name="keepPublicIp"></param>
        /// <param name="autoGrow">
        /// `null` turns auto-grow off
        /// </param>
        /// <param name="diskPerformance">
        /// Changes the disk performance live
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.PatchVpsResponse> EditVpsByNamespaceByVpsIdAsync(
            string @namespace,
            string vpsId,
            string? name = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            bool? keepPublicIp = default,
            global::HuggingFace.PatchVpsRequestAutoGrow? autoGrow = default,
            string? diskPerformance = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}