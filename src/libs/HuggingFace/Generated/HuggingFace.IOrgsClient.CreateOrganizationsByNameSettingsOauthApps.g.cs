#nullable enable

namespace HuggingFace
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// OAuth app policy<br/>
        /// Turn admin approval of third-party OAuth apps on or off.<br/>
        /// While it's on, OAuth tokens only get a member's rights in the organization for apps an admin has approved.<br/>
        /// Third-party means any app not made by Hugging Face and not owned by or bound to the organization.<br/>
        /// That includes the apps of the organization's own Spaces, because any member who can write to a Space can enable OAuth on it.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateOrganizationsSettingsOauthAppsResponse> CreateOrganizationsByNameSettingsOauthAppsAsync(
            string name,

            global::HuggingFace.CreateOrganizationsSettingsOauthAppsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// OAuth app policy<br/>
        /// Turn admin approval of third-party OAuth apps on or off.<br/>
        /// While it's on, OAuth tokens only get a member's rights in the organization for apps an admin has approved.<br/>
        /// Third-party means any app not made by Hugging Face and not owned by or bound to the organization.<br/>
        /// That includes the apps of the organization's own Spaces, because any member who can write to a Space can enable OAuth on it.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateOrganizationsSettingsOauthAppsResponse>> CreateOrganizationsByNameSettingsOauthAppsAsResponseAsync(
            string name,

            global::HuggingFace.CreateOrganizationsSettingsOauthAppsRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// OAuth app policy<br/>
        /// Turn admin approval of third-party OAuth apps on or off.<br/>
        /// While it's on, OAuth tokens only get a member's rights in the organization for apps an admin has approved.<br/>
        /// Third-party means any app not made by Hugging Face and not owned by or bound to the organization.<br/>
        /// That includes the apps of the organization's own Spaces, because any member who can write to a Space can enable OAuth on it.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="requiresApproval"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.CreateOrganizationsSettingsOauthAppsResponse> CreateOrganizationsByNameSettingsOauthAppsAsync(
            string name,
            bool requiresApproval,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}