#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Update token policy<br/>
        /// Set whether members must use fine-grained tokens, whether those tokens need admin approval, and whether tokens must be scoped to specific repositories. With `exemptExistingClassicTokens`, READ/WRITE tokens created before it was enabled keep working without approval, so members can migrate to fine-grained tokens at their own pace. Fine-grained tokens are not exempt. Omitted `exemptExistingClassicTokens`, `requiresApproval` and `requiresRepoScope` keep their current value. They are stored as false when `enforceFineGrained` is false. Enabling approval marks existing fine-grained tokens that can access the org as pending.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateOrganizationsSettingsTokensResponse> CreateOrganizationsByNameSettingsTokensAsync(
            string name,

            global::HuggingFace.CreateOrganizationsSettingsTokensRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update token policy<br/>
        /// Set whether members must use fine-grained tokens, whether those tokens need admin approval, and whether tokens must be scoped to specific repositories. With `exemptExistingClassicTokens`, READ/WRITE tokens created before it was enabled keep working without approval, so members can migrate to fine-grained tokens at their own pace. Fine-grained tokens are not exempt. Omitted `exemptExistingClassicTokens`, `requiresApproval` and `requiresRepoScope` keep their current value. They are stored as false when `enforceFineGrained` is false. Enabling approval marks existing fine-grained tokens that can access the org as pending.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateOrganizationsSettingsTokensResponse>> CreateOrganizationsByNameSettingsTokensAsResponseAsync(
            string name,

            global::HuggingFace.CreateOrganizationsSettingsTokensRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update token policy<br/>
        /// Set whether members must use fine-grained tokens, whether those tokens need admin approval, and whether tokens must be scoped to specific repositories. With `exemptExistingClassicTokens`, READ/WRITE tokens created before it was enabled keep working without approval, so members can migrate to fine-grained tokens at their own pace. Fine-grained tokens are not exempt. Omitted `exemptExistingClassicTokens`, `requiresApproval` and `requiresRepoScope` keep their current value. They are stored as false when `enforceFineGrained` is false. Enabling approval marks existing fine-grained tokens that can access the org as pending.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="enforceFineGrained"></param>
        /// <param name="exemptExistingClassicTokens"></param>
        /// <param name="requiresApproval"></param>
        /// <param name="requiresRepoScope"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateOrganizationsSettingsTokensResponse> CreateOrganizationsByNameSettingsTokensAsync(
            string name,
            bool enforceFineGrained,
            bool? exemptExistingClassicTokens = default,
            bool? requiresApproval = default,
            bool? requiresRepoScope = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}