#nullable enable

namespace HuggingFace
{
    public partial interface IResourceGroupsClient
    {
        /// <summary>
        /// Unlink SCIM group<br/>
        /// Unlink a SCIM group from a resource group. Members of the SCIM group are removed from the resource group, unless another linked SCIM group still maps them to it.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupId"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.DeleteOrganizationsScimGroupsResourceGroupsResponseItem>> DeleteOrganizationsByNameScimGroupsByGroupIdResourceGroupsByResourceGroupIdAsync(
            string name,
            string groupId,
            string resourceGroupId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Unlink SCIM group<br/>
        /// Unlink a SCIM group from a resource group. Members of the SCIM group are removed from the resource group, unless another linked SCIM group still maps them to it.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupId"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::HuggingFace.DeleteOrganizationsScimGroupsResourceGroupsResponseItem>>> DeleteOrganizationsByNameScimGroupsByGroupIdResourceGroupsByResourceGroupIdAsResponseAsync(
            string name,
            string groupId,
            string resourceGroupId,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}