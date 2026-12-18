#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Train a Signature Model<br/>
        /// Starts training on the dataset from the Signature Model's latest profile. Training settings are chosen for you from that profile.<br/>
        /// The profile must have `passed`. If it's stale, blocked or failed, or there's no profile yet, the response is a `409` `profile_required`; profile the Signature Model again.<br/>
        /// Works while the Signature Model is a `draft`, `failed` or `cancelled`. One that's `awaiting_selection` is refused: finalize it to keep a checkpoint, or create a new Signature Model.<br/>
        /// The Signature Model is `training` until the run ends. It then moves to `awaiting_selection` with `checkpoints` to compare, to `failed`, or to `cancelled` if you cancelled it. Check on it at the `Retry-After` interval.<br/>
        /// Once the Signature Model is `awaiting_selection`, finalize it by its `expires_at`, 7 days after the run ends. Soon after that, it expires and its checkpoints are deleted.<br/>
        /// A `500` may mean training started anyway, in which case a retry returns `409`; get the Signature Model to check.<br/>
        /// Training is priced by the number of tracks in the dataset: 300 credits for up to 50, 400 for up to 100, and 600 for up to 250. Your balance is checked before the run starts, and a `402` starts nothing. You're charged when the run succeeds, or when you cancel it more than 5 minutes after training started (`training_run.started_at`). A run that fails, or that you cancel sooner, isn't charged.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> TrainFineTuneAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Train a Signature Model<br/>
        /// Starts training on the dataset from the Signature Model's latest profile. Training settings are chosen for you from that profile.<br/>
        /// The profile must have `passed`. If it's stale, blocked or failed, or there's no profile yet, the response is a `409` `profile_required`; profile the Signature Model again.<br/>
        /// Works while the Signature Model is a `draft`, `failed` or `cancelled`. One that's `awaiting_selection` is refused: finalize it to keep a checkpoint, or create a new Signature Model.<br/>
        /// The Signature Model is `training` until the run ends. It then moves to `awaiting_selection` with `checkpoints` to compare, to `failed`, or to `cancelled` if you cancelled it. Check on it at the `Retry-After` interval.<br/>
        /// Once the Signature Model is `awaiting_selection`, finalize it by its `expires_at`, 7 days after the run ends. Soon after that, it expires and its checkpoints are deleted.<br/>
        /// A `500` may mean training started anyway, in which case a retry returns `409`; get the Signature Model to check.<br/>
        /// Training is priced by the number of tracks in the dataset: 300 credits for up to 50, 400 for up to 100, and 600 for up to 250. Your balance is checked before the run starts, and a `402` starts nothing. You're charged when the run succeeds, or when you cancel it more than 5 minutes after training started (`training_run.started_at`). A run that fails, or that you cancel sooner, isn't charged.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> TrainFineTuneAsResponseAsync(
            global::System.Guid id,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}