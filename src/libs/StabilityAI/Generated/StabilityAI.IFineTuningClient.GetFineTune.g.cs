#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Get a Signature Model<br/>
        /// Returns the Signature Model, with its latest profile and the checkpoints of its latest training run. Use it to check progress while the Signature Model is `profiling` or `training`: those responses include `Retry-After`, the seconds to wait before checking again.<br/>
        /// Sample links expire. Get the Signature Model again for new ones.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> GetFineTuneAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a Signature Model<br/>
        /// Returns the Signature Model, with its latest profile and the checkpoints of its latest training run. Use it to check progress while the Signature Model is `profiling` or `training`: those responses include `Retry-After`, the seconds to wait before checking again.<br/>
        /// Sample links expire. Get the Signature Model again for new ones.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> GetFineTuneAsResponseAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}