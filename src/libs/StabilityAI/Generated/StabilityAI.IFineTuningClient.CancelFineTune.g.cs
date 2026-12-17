#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Cancel training<br/>
        /// Stops the Signature Model's training run and moves it to `cancelled`. Only a Signature Model that's `training` can be cancelled. Afterwards you can train it again, or upload new files and profile again.<br/>
        /// Cancelling more than 5 minutes after training starts (`training_run.started_at`) is charged in full, as a finished run is. Cancelling sooner, or while `training_run.started_at` is still `null`, isn't charged.<br/>
        /// A `500` may mean training was cancelled anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> CancelFineTuneAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel training<br/>
        /// Stops the Signature Model's training run and moves it to `cancelled`. Only a Signature Model that's `training` can be cancelled. Afterwards you can train it again, or upload new files and profile again.<br/>
        /// Cancelling more than 5 minutes after training starts (`training_run.started_at`) is charged in full, as a finished run is. Cancelling sooner, or while `training_run.started_at` is still `null`, isn't charged.<br/>
        /// A `500` may mean training was cancelled anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> CancelFineTuneAsResponseAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}