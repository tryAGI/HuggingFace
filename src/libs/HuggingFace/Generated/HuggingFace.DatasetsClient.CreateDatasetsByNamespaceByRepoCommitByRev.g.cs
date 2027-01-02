
#nullable enable

namespace HuggingFace
{
    public partial class DatasetsClient
    {


        private static readonly global::HuggingFace.EndPointSecurityRequirement s_CreateDatasetsByNamespaceByRepoCommitByRevSecurityRequirement0 =
            new global::HuggingFace.EndPointSecurityRequirement
            {
                Authorizations = new global::HuggingFace.EndPointAuthorizationRequirement[]
                {                    new global::HuggingFace.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::HuggingFace.EndPointSecurityRequirement[] s_CreateDatasetsByNamespaceByRepoCommitByRevSecurityRequirements =
            new global::HuggingFace.EndPointSecurityRequirement[]
            {                s_CreateDatasetsByNamespaceByRepoCommitByRevSecurityRequirement0,
            };
        partial void PrepareCreateDatasetsByNamespaceByRepoCommitByRevArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string @namespace,
            ref string repo,
            ref string rev,
            ref string? createPr,
            ref string? hotReload,
            ref global::HuggingFace.CreateDatasetsCommitContentType? contentType);
        partial void PrepareCreateDatasetsByNamespaceByRepoCommitByRevRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string @namespace,
            string repo,
            string rev,
            string? createPr,
            string? hotReload,
            global::HuggingFace.CreateDatasetsCommitContentType? contentType);
        partial void ProcessCreateDatasetsByNamespaceByRepoCommitByRevResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateDatasetsByNamespaceByRepoCommitByRevResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Commit<br/>
        /// For legacy reason, we support both `application/json` and `application/x-ndjson` but we recommend using `application/x-ndjson` to create a commit.<br/>
        /// JSON-lines payload:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "key": "header",<br/>
        ///   "value": {<br/>
        ///     "summary": "string (REQUIRED)",<br/>
        ///     "description": "string (OPTIONAL - defaults to empty string)",<br/>
        ///     "parentCommit": "string (OPTIONAL - full commit SHA, 40 or 64 hex characters)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "file",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED)",<br/>
        ///     "content": "string (OPTIONAL - required if oldPath not set)",<br/>
        ///     "encoding": "utf-8 | base64 (OPTIONAL - defaults to utf-8)",<br/>
        ///     "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "deletedEntry",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "lfsFile",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED - max 1000 chars)",<br/>
        ///     "oid": "string (OPTIONAL - required if oldPath not set, 64 hex chars)",<br/>
        ///     "algo": "sha256 (OPTIONAL - only sha256 supported)",<br/>
        ///     "size": "number (OPTIONAL - required if oldPath is set)",<br/>
        ///     "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// JSON payload:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "summary": "string (REQUIRED)",<br/>
        ///   "description": "string (OPTIONAL - defaults to empty string)",<br/>
        ///   "parentCommit": "string (OPTIONAL - full commit SHA, 40 or 64 hex characters)"<br/>
        ///   "files": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED)",<br/>
        ///       "content": "string (OPTIONAL - required if oldPath not set)",<br/>
        ///       "encoding": "utf-8 | base64 (OPTIONAL - defaults to utf-8)",<br/>
        ///       "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "deletedEntries": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED)"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "lfsFiles": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED - max 1000 chars)",<br/>
        ///       "oid": "string (OPTIONAL - required if oldPath not set, 64 hex chars)",<br/>
        ///       "algo": "sha256 (OPTIONAL - only sha256 supported)",<br/>
        ///       "size": "number (OPTIONAL - required if oldPath is set)",<br/>
        ///       "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }<br/>
        /// ```
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="repo"></param>
        /// <param name="rev"></param>
        /// <param name="createPr">
        /// Whether to create a pull request from the commit
        /// </param>
        /// <param name="hotReload">
        /// For Spaces, whether to try to hot reload the commit (only for single python files updates)
        /// </param>
        /// <param name="contentType">
        /// `application/x-ndjson` if you to commit by json lines<br/>
        /// Default Value: application/x-ndjson
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::HuggingFace.CreateDatasetsCommitResponse> CreateDatasetsByNamespaceByRepoCommitByRevAsync(
            string @namespace,
            string repo,
            string rev,
            string? createPr = default,
            string? hotReload = default,
            global::HuggingFace.CreateDatasetsCommitContentType? contentType = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateDatasetsByNamespaceByRepoCommitByRevAsResponseAsync(
                @namespace: @namespace,
                repo: repo,
                rev: rev,
                createPr: createPr,
                hotReload: hotReload,
                contentType: contentType,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Commit<br/>
        /// For legacy reason, we support both `application/json` and `application/x-ndjson` but we recommend using `application/x-ndjson` to create a commit.<br/>
        /// JSON-lines payload:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "key": "header",<br/>
        ///   "value": {<br/>
        ///     "summary": "string (REQUIRED)",<br/>
        ///     "description": "string (OPTIONAL - defaults to empty string)",<br/>
        ///     "parentCommit": "string (OPTIONAL - full commit SHA, 40 or 64 hex characters)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "file",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED)",<br/>
        ///     "content": "string (OPTIONAL - required if oldPath not set)",<br/>
        ///     "encoding": "utf-8 | base64 (OPTIONAL - defaults to utf-8)",<br/>
        ///     "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "deletedEntry",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED)"<br/>
        ///   }<br/>
        /// }<br/>
        /// {<br/>
        ///   "key": "lfsFile",<br/>
        ///   "value": {<br/>
        ///     "path": "string (REQUIRED - max 1000 chars)",<br/>
        ///     "oid": "string (OPTIONAL - required if oldPath not set, 64 hex chars)",<br/>
        ///     "algo": "sha256 (OPTIONAL - only sha256 supported)",<br/>
        ///     "size": "number (OPTIONAL - required if oldPath is set)",<br/>
        ///     "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// JSON payload:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "summary": "string (REQUIRED)",<br/>
        ///   "description": "string (OPTIONAL - defaults to empty string)",<br/>
        ///   "parentCommit": "string (OPTIONAL - full commit SHA, 40 or 64 hex characters)"<br/>
        ///   "files": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED)",<br/>
        ///       "content": "string (OPTIONAL - required if oldPath not set)",<br/>
        ///       "encoding": "utf-8 | base64 (OPTIONAL - defaults to utf-8)",<br/>
        ///       "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "deletedEntries": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED)"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "lfsFiles": [<br/>
        ///     {<br/>
        ///       "path": "string (REQUIRED - max 1000 chars)",<br/>
        ///       "oid": "string (OPTIONAL - required if oldPath not set, 64 hex chars)",<br/>
        ///       "algo": "sha256 (OPTIONAL - only sha256 supported)",<br/>
        ///       "size": "number (OPTIONAL - required if oldPath is set)",<br/>
        ///       "oldPath": "string (OPTIONAL - for move/rename operations)"<br/>
        ///     }<br/>
        ///   ]<br/>
        /// }<br/>
        /// ```
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="repo"></param>
        /// <param name="rev"></param>
        /// <param name="createPr">
        /// Whether to create a pull request from the commit
        /// </param>
        /// <param name="hotReload">
        /// For Spaces, whether to try to hot reload the commit (only for single python files updates)
        /// </param>
        /// <param name="contentType">
        /// `application/x-ndjson` if you to commit by json lines<br/>
        /// Default Value: application/x-ndjson
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HuggingFace.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateDatasetsCommitResponse>> CreateDatasetsByNamespaceByRepoCommitByRevAsResponseAsync(
            string @namespace,
            string repo,
            string rev,
            string? createPr = default,
            string? hotReload = default,
            global::HuggingFace.CreateDatasetsCommitContentType? contentType = default,
            global::HuggingFace.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareCreateDatasetsByNamespaceByRepoCommitByRevArguments(
                httpClient: HttpClient,
                @namespace: ref @namespace,
                repo: ref repo,
                rev: ref rev,
                createPr: ref createPr,
                hotReload: ref hotReload,
                contentType: ref contentType);


            var __authorizations = global::HuggingFace.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateDatasetsByNamespaceByRepoCommitByRevSecurityRequirements,
                operationName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync");

            using var __timeoutCancellationTokenSource = global::HuggingFace.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::HuggingFace.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::HuggingFace.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::HuggingFace.PathBuilder(
                                path: $"/api/datasets/{@namespace}/{repo}/commit/{rev}",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("create_pr", createPr)
                                .AddOptionalParameter("hot_reload", hotReload)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::HuggingFace.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (contentType != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Content-Type", contentType?.ToValueString() ?? string.Empty);
            }

                global::HuggingFace.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateDatasetsByNamespaceByRepoCommitByRevRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    @namespace: @namespace,
                    repo: repo,
                    rev: rev,
                    createPr: createPr,
                    hotReload: hotReload,
                    contentType: contentType);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::HuggingFace.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::HuggingFace.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createDatasetsByNamespaceByRepoCommitByRev",
                                methodName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync",
                                pathTemplate: "$\"/api/datasets/{@namespace}/{repo}/commit/{rev}\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::HuggingFace.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::HuggingFace.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::HuggingFace.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::HuggingFace.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createDatasetsByNamespaceByRepoCommitByRev",
                                methodName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync",
                                pathTemplate: "$\"/api/datasets/{@namespace}/{repo}/commit/{rev}\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::HuggingFace.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::HuggingFace.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::HuggingFace.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::HuggingFace.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::HuggingFace.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::HuggingFace.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createDatasetsByNamespaceByRepoCommitByRev",
                                methodName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync",
                                pathTemplate: "$\"/api/datasets/{@namespace}/{repo}/commit/{rev}\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::HuggingFace.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCreateDatasetsByNamespaceByRepoCommitByRevResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::HuggingFace.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::HuggingFace.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createDatasetsByNamespaceByRepoCommitByRev",
                                methodName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync",
                                pathTemplate: "$\"/api/datasets/{@namespace}/{repo}/commit/{rev}\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::HuggingFace.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::HuggingFace.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createDatasetsByNamespaceByRepoCommitByRev",
                                methodName: "CreateDatasetsByNamespaceByRepoCommitByRevAsync",
                                pathTemplate: "$\"/api/datasets/{@namespace}/{repo}/commit/{rev}\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateDatasetsByNamespaceByRepoCommitByRevResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::HuggingFace.CreateDatasetsCommitResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateDatasetsCommitResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::HuggingFace.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::HuggingFace.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::HuggingFace.CreateDatasetsCommitResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::HuggingFace.AutoSDKHttpResponse<global::HuggingFace.CreateDatasetsCommitResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::HuggingFace.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::HuggingFace.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}