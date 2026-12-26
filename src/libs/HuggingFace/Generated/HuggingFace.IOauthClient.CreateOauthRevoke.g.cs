#nullable enable

namespace HuggingFace
{
    public partial interface IOauthClient
    {
        /// <summary>
        /// Revoke OAuth token<br/>
        /// Revoke an OAuth 2.0 access token or refresh token (RFC 7009). Revoking a refresh token invalidates all access tokens minted from it; revoking an access token also invalidates its paired refresh token (if any) and sibling access tokens. Confidential clients must authenticate via HTTP Basic or `client_id`/`client_secret` in the body; public clients pass `client_id`. Always returns 200 when client authentication succeeds, even if the token is invalid, already revoked, or does not belong to the client.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateOauthRevokeAsync(

            global::HuggingFace.CreateOauthRevokeRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke OAuth token<br/>
        /// Revoke an OAuth 2.0 access token or refresh token (RFC 7009). Revoking a refresh token invalidates all access tokens minted from it; revoking an access token also invalidates its paired refresh token (if any) and sibling access tokens. Confidential clients must authenticate via HTTP Basic or `client_id`/`client_secret` in the body; public clients pass `client_id`. Always returns 200 when client authentication succeeds, even if the token is invalid, already revoked, or does not belong to the client.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse> CreateOauthRevokeAsResponseAsync(

            global::HuggingFace.CreateOauthRevokeRequest request,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke OAuth token<br/>
        /// Revoke an OAuth 2.0 access token or refresh token (RFC 7009). Revoking a refresh token invalidates all access tokens minted from it; revoking an access token also invalidates its paired refresh token (if any) and sibling access tokens. Confidential clients must authenticate via HTTP Basic or `client_id`/`client_secret` in the body; public clients pass `client_id`. Always returns 200 when client authentication succeeds, even if the token is invalid, already revoked, or does not belong to the client.
        /// </summary>
        /// <param name="token">
        /// The OAuth access token or refresh token to revoke
        /// </param>
        /// <param name="tokenTypeHint">
        /// Optional hint about the token type ("access_token" or "refresh_token")
        /// </param>
        /// <param name="clientId">
        /// OAuth client ID (required unless using Basic auth)
        /// </param>
        /// <param name="clientSecret">
        /// OAuth client secret for client_secret_post authentication
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task CreateOauthRevokeAsync(
            string token,
            string? tokenTypeHint = default,
            string? clientId = default,
            string? clientSecret = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}