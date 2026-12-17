#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Delete a Signature Model<br/>
        /// Permanently deletes the Signature Model, with its training runs and checkpoints. Afterwards, requests for it return `404`. A Signature Model can't be deleted while it's `training`; cancel training first.<br/>
        /// If a delete returns `500` and you retry, the retry can return `404`: the first delete may have gone through.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteFineTuneAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a Signature Model<br/>
        /// Permanently deletes the Signature Model, with its training runs and checkpoints. Afterwards, requests for it return `404`. A Signature Model can't be deleted while it's `training`; cancel training first.<br/>
        /// If a delete returns `500` and you retry, the retry can return `404`: the first delete may have gone through.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse> DeleteFineTuneAsResponseAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}