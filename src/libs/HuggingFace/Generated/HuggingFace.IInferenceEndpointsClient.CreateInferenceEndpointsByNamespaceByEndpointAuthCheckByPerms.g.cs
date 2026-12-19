#nullable enable

namespace HuggingFace
{
    public partial interface IInferenceEndpointsClient
    {
        /// <summary>
        /// Check access<br/>
        /// Check if the user has access to the inference endpoint
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="endpoint"></param>
        /// <param name="perms"></param>
        /// <param name="own"></param>
        /// <param name="isCreator"></param>
        /// <param name="creatorId"></param>
        /// <param name="incurCost"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="billedResourceGroupId">
        /// Resource group the endpoint is billed to, checked against its spend limit when `incur_cost` is set. Unlike `resource_group_id`, it doesn't change the access check.
        /// </param>
        /// <param name="repoId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateInferenceEndpointsAuthCheckResponse> CreateInferenceEndpointsByNamespaceByEndpointAuthCheckByPermsAsync(
            string @namespace,
            string endpoint,
            global::HuggingFace.CreateInferenceEndpointsAuthCheckPerms perms,
            string? own = default,
            string? isCreator = default,
            string? creatorId = default,
            string? incurCost = default,
            string? resourceGroupId = default,
            string? billedResourceGroupId = default,
            string? repoId = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check access<br/>
        /// Check if the user has access to the inference endpoint
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="endpoint"></param>
        /// <param name="perms"></param>
        /// <param name="own"></param>
        /// <param name="isCreator"></param>
        /// <param name="creatorId"></param>
        /// <param name="incurCost"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="billedResourceGroupId">
        /// Resource group the endpoint is billed to, checked against its spend limit when `incur_cost` is set. Unlike `resource_group_id`, it doesn't change the access check.
        /// </param>
        /// <param name="repoId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateInferenceEndpointsAuthCheckResponse>> CreateInferenceEndpointsByNamespaceByEndpointAuthCheckByPermsAsResponseAsync(
            string @namespace,
            string endpoint,
            global::HuggingFace.CreateInferenceEndpointsAuthCheckPerms perms,
            string? own = default,
            string? isCreator = default,
            string? creatorId = default,
            string? incurCost = default,
            string? resourceGroupId = default,
            string? billedResourceGroupId = default,
            string? repoId = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}