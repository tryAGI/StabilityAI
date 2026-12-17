#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Create a Signature Model<br/>
        /// Creates a Signature Model as a `draft`. Next, get upload URLs for your training audio.<br/>
        /// `accept_terms` must be `true`. If it's missing or `false` and nothing else is wrong, the response is a `400` `terms_not_accepted`; alongside other problems, it's a `400` `bad_request`. `base_model` can't be changed later.<br/>
        /// A create that times out or returns `500` may have created the Signature Model anyway, so retrying it can make a duplicate. List your Signature Models to check before you retry.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> CreateFineTuneAsync(

            global::StabilityAI.SignatureModelCreateRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Signature Model<br/>
        /// Creates a Signature Model as a `draft`. Next, get upload URLs for your training audio.<br/>
        /// `accept_terms` must be `true`. If it's missing or `false` and nothing else is wrong, the response is a `400` `terms_not_accepted`; alongside other problems, it's a `400` `bad_request`. `base_model` can't be changed later.<br/>
        /// A create that times out or returns `500` may have created the Signature Model anyway, so retrying it can make a duplicate. List your Signature Models to check before you retry.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> CreateFineTuneAsResponseAsync(

            global::StabilityAI.SignatureModelCreateRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Signature Model<br/>
        /// Creates a Signature Model as a `draft`. Next, get upload URLs for your training audio.<br/>
        /// `accept_terms` must be `true`. If it's missing or `false` and nothing else is wrong, the response is a `400` `terms_not_accepted`; alongside other problems, it's a `400` `bad_request`. `base_model` can't be changed later.<br/>
        /// A create that times out or returns `500` may have created the Signature Model anyway, so retrying it can make a duplicate. List your Signature Models to check before you retry.
        /// </summary>
        /// <param name="name">
        /// A name for the Signature Model.<br/>
        /// Example: Acme sonic logo
        /// </param>
        /// <param name="description">
        /// A description, for your own reference.<br/>
        /// Example: Short brand stingers, bright synth
        /// </param>
        /// <param name="baseModel">
        /// The model to fine-tune. Only `stable-audio-3` for now; more may be added. Can't be changed later.
        /// </param>
        /// <param name="samplePrompts">
        /// Exactly 3 prompts, each up to 1000 characters. Each checkpoint makes one sample from each prompt, so you can compare checkpoints by ear.<br/>
        /// Example: [acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]
        /// </param>
        /// <param name="acceptTerms">
        /// Must be `true`. Creating a Signature Model accepts the terms at https://stability.ai/terms-of-service.
        /// </param>
        /// <param name="metadata">
        /// Your own key-value pairs, returned unchanged: up to 16, with each key and value a string of up to 500 characters. Values must be text: send numbers, booleans, lists or objects as strings.<br/>
        /// Example: {"customer_ref":"campaign-42"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> CreateFineTuneAsync(
            string name,
            global::System.Collections.Generic.IList<string> samplePrompts,
            bool acceptTerms,
            string? description = default,
            global::StabilityAI.SignatureModelCreateRequestBaseModel baseModel = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}