#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Update a Signature Model<br/>
        /// Changes a Signature Model's `name`, `description`, `metadata` or `sample_prompts`. The first three can change in any status but `expired`, even during training. `sample_prompts` can only change while it's a `draft`. `base_model` can't be changed.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> UpdateFineTuneAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelUpdateRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Signature Model<br/>
        /// Changes a Signature Model's `name`, `description`, `metadata` or `sample_prompts`. The first three can change in any status but `expired`, even during training. `sample_prompts` can only change while it's a `draft`. `base_model` can't be changed.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> UpdateFineTuneAsResponseAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelUpdateRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Signature Model<br/>
        /// Changes a Signature Model's `name`, `description`, `metadata` or `sample_prompts`. The first three can change in any status but `expired`, even during training. `sample_prompts` can only change while it's a `draft`. `base_model` can't be changed.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="name">
        /// A name for the Signature Model.<br/>
        /// Example: Acme sonic logo
        /// </param>
        /// <param name="description">
        /// A new description, or `null` to clear it.<br/>
        /// Example: Short brand stingers, bright synth
        /// </param>
        /// <param name="metadata">
        /// Replaces all your key-value pairs: up to 16, with each key and value a string of up to 500 characters. Values must be text. `{}` clears them.<br/>
        /// Example: {"customer_ref":"campaign-42"}
        /// </param>
        /// <param name="samplePrompts">
        /// Can only change while the Signature Model is a `draft`.<br/>
        /// Example: [acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> UpdateFineTuneAsync(
            global::System.Guid id,
            string? name = default,
            object? description = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            global::System.Collections.Generic.IList<string>? samplePrompts = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}