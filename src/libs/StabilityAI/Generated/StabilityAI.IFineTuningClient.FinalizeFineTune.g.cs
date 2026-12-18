#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Finalize a Signature Model<br/>
        /// Keeps one checkpoint as the Signature Model's result and makes it `finalized`, ready to generate with. Only a Signature Model that's `awaiting_selection` can be finalized, so you can compare every checkpoint's samples first. Finalizing isn't charged.<br/>
        /// Finalize by the Signature Model's `expires_at`, 7 days after the training run ends. Soon after that, it expires and its checkpoints are deleted.<br/>
        /// Finalizing is permanent: a finalized Signature Model can't be trained again. For a different result, create a new one. The other checkpoints and every sample are deleted soon after the `expires_at` shown while the Signature Model was `awaiting_selection`, and finalizing doesn't extend it. A finalized Signature Model shows `expires_at` as `null`, so note it before you finalize, and listen to the samples first.<br/>
        /// A `500` may mean the Signature Model was finalized anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> FinalizeFineTuneAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelFinalizeRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Finalize a Signature Model<br/>
        /// Keeps one checkpoint as the Signature Model's result and makes it `finalized`, ready to generate with. Only a Signature Model that's `awaiting_selection` can be finalized, so you can compare every checkpoint's samples first. Finalizing isn't charged.<br/>
        /// Finalize by the Signature Model's `expires_at`, 7 days after the training run ends. Soon after that, it expires and its checkpoints are deleted.<br/>
        /// Finalizing is permanent: a finalized Signature Model can't be trained again. For a different result, create a new one. The other checkpoints and every sample are deleted soon after the `expires_at` shown while the Signature Model was `awaiting_selection`, and finalizing doesn't extend it. A finalized Signature Model shows `expires_at` as `null`, so note it before you finalize, and listen to the samples first.<br/>
        /// A `500` may mean the Signature Model was finalized anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> FinalizeFineTuneAsResponseAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelFinalizeRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Finalize a Signature Model<br/>
        /// Keeps one checkpoint as the Signature Model's result and makes it `finalized`, ready to generate with. Only a Signature Model that's `awaiting_selection` can be finalized, so you can compare every checkpoint's samples first. Finalizing isn't charged.<br/>
        /// Finalize by the Signature Model's `expires_at`, 7 days after the training run ends. Soon after that, it expires and its checkpoints are deleted.<br/>
        /// Finalizing is permanent: a finalized Signature Model can't be trained again. For a different result, create a new one. The other checkpoints and every sample are deleted soon after the `expires_at` shown while the Signature Model was `awaiting_selection`, and finalizing doesn't extend it. A finalized Signature Model shows `expires_at` as `null`, so note it before you finalize, and listen to the samples first.<br/>
        /// A `500` may mean the Signature Model was finalized anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="checkpointId">
        /// The checkpoint to keep: the `id` of one of the Signature Model's `checkpoints`.<br/>
        /// Example: c1d2e3f4-0000-4000-8000-000000000001
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> FinalizeFineTuneAsync(
            global::System.Guid id,
            global::System.Guid checkpointId,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}