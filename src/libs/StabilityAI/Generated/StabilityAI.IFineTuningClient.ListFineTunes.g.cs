#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// List Signature Models<br/>
        /// Lists your Signature Models, newest first, one page at a time. Filter with `status` and `profile_status`.<br/>
        /// To get the next page, pass `next_cursor` back as `cursor` with the same filters. A page can hold fewer than `limit` Signature Models even when more follow, so keep going until `next_cursor` is `null`.<br/>
        /// An unknown query parameter is a `400` `bad_request`. A cursor that's malformed or no longer valid is a `400` `invalid_cursor`; list again without one.<br/>
        /// While any Signature Model on the page is `profiling` or `training`, the response includes `Retry-After`: the seconds to wait before checking again.
        /// </summary>
        /// <param name="status">
        /// Only Signature Models in these statuses: one or more of `draft`, `profiling`, `training`, `awaiting_selection`, `finalized`, `failed`, `cancelled`, `expired`, separated by commas, such as `draft,profiling`. Send `status` once.<br/>
        /// Example: draft,profiling
        /// </param>
        /// <param name="profileStatus">
        /// Only Signature Models whose `profile_status` is this value.<br/>
        /// Example: passed
        /// </param>
        /// <param name="limit">
        /// The most Signature Models a page holds, from 1 to 100. Defaults to 20.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="cursor">
        /// The `next_cursor` from the previous page, unchanged. Send the same filters with it. Leave it out to start from the newest Signature Model.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModelPage> ListFineTunesAsync(
            string? status = default,
            global::StabilityAI.ListFineTunesProfileStatus? profileStatus = default,
            int? limit = default,
            string? cursor = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Signature Models<br/>
        /// Lists your Signature Models, newest first, one page at a time. Filter with `status` and `profile_status`.<br/>
        /// To get the next page, pass `next_cursor` back as `cursor` with the same filters. A page can hold fewer than `limit` Signature Models even when more follow, so keep going until `next_cursor` is `null`.<br/>
        /// An unknown query parameter is a `400` `bad_request`. A cursor that's malformed or no longer valid is a `400` `invalid_cursor`; list again without one.<br/>
        /// While any Signature Model on the page is `profiling` or `training`, the response includes `Retry-After`: the seconds to wait before checking again.
        /// </summary>
        /// <param name="status">
        /// Only Signature Models in these statuses: one or more of `draft`, `profiling`, `training`, `awaiting_selection`, `finalized`, `failed`, `cancelled`, `expired`, separated by commas, such as `draft,profiling`. Send `status` once.<br/>
        /// Example: draft,profiling
        /// </param>
        /// <param name="profileStatus">
        /// Only Signature Models whose `profile_status` is this value.<br/>
        /// Example: passed
        /// </param>
        /// <param name="limit">
        /// The most Signature Models a page holds, from 1 to 100. Defaults to 20.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="cursor">
        /// The `next_cursor` from the previous page, unchanged. Send the same filters with it. Leave it out to start from the newest Signature Model.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModelPage>> ListFineTunesAsResponseAsync(
            string? status = default,
            global::StabilityAI.ListFineTunesProfileStatus? profileStatus = default,
            int? limit = default,
            string? cursor = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}