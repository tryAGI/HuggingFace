#nullable enable

namespace HuggingFace
{
    public partial interface IResourceGroupsClient
    {
        /// <summary>
        /// Link SCIM group<br/>
        /// Link a SCIM group to a resource group with the given role, or change the role of an existing link. Members of the SCIM group are added to the resource group, which then stays in sync with the SCIM group's members.<br/>
        /// A resource group must have no members and auto-join disabled when it's first linked. The SCIM group id is the `id` returned by the SCIM `/Groups` endpoints.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupId"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsResponseItem>> PutOrganizationsByNameScimGroupsByGroupIdResourceGroupsByResourceGroupIdAsync(
            string name,
            string groupId,
            string resourceGroupId,

            global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Link SCIM group<br/>
        /// Link a SCIM group to a resource group with the given role, or change the role of an existing link. Members of the SCIM group are added to the resource group, which then stays in sync with the SCIM group's members.<br/>
        /// A resource group must have no members and auto-join disabled when it's first linked. The SCIM group id is the `id` returned by the SCIM `/Groups` endpoints.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupId"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsResponseItem>>> PutOrganizationsByNameScimGroupsByGroupIdResourceGroupsByResourceGroupIdAsResponseAsync(
            string name,
            string groupId,
            string resourceGroupId,

            global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Link SCIM group<br/>
        /// Link a SCIM group to a resource group with the given role, or change the role of an existing link. Members of the SCIM group are added to the resource group, which then stays in sync with the SCIM group's members.<br/>
        /// A resource group must have no members and auto-join disabled when it's first linked. The SCIM group id is the `id` returned by the SCIM `/Groups` endpoints.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupId"></param>
        /// <param name="resourceGroupId"></param>
        /// <param name="role"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsResponseItem>> PutOrganizationsByNameScimGroupsByGroupIdResourceGroupsByResourceGroupIdAsync(
            string name,
            string groupId,
            string resourceGroupId,
            global::HuggingFace.PutOrganizationsScimGroupsResourceGroupsRequestRole role,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}