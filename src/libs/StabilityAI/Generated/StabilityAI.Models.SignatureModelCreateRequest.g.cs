
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// A new Signature Model.
    /// </summary>
    public sealed partial class SignatureModelCreateRequest
    {
        /// <summary>
        /// A name for the Signature Model.<br/>
        /// Example: Acme sonic logo
        /// </summary>
        /// <example>Acme sonic logo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// A description, for your own reference.<br/>
        /// Example: Short brand stingers, bright synth
        /// </summary>
        /// <example>Short brand stingers, bright synth</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The model to fine-tune. Only `stable-audio-3` for now; more may be added. Can't be changed later.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelCreateRequestBaseModelJsonConverter))]
        public global::StabilityAI.SignatureModelCreateRequestBaseModel BaseModel { get; set; }

        /// <summary>
        /// Exactly 3 prompts, each up to 1000 characters. Each checkpoint makes one sample from each prompt, so you can compare checkpoints by ear.<br/>
        /// Example: [acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]
        /// </summary>
        /// <example>[acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_prompts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SamplePrompts { get; set; }

        /// <summary>
        /// Must be `true`. Creating a Signature Model accepts the terms at https://stability.ai/terms-of-service.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accept_terms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AcceptTerms { get; set; }

        /// <summary>
        /// Your own key-value pairs, returned unchanged: up to 16, with each key and value a string of up to 500 characters. Values must be text: send numbers, booleans, lists or objects as strings.<br/>
        /// Example: {"customer_ref":"campaign-42"}
        /// </summary>
        /// <example>{"customer_ref":"campaign-42"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelCreateRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// A name for the Signature Model.<br/>
        /// Example: Acme sonic logo
        /// </param>
        /// <param name="samplePrompts">
        /// Exactly 3 prompts, each up to 1000 characters. Each checkpoint makes one sample from each prompt, so you can compare checkpoints by ear.<br/>
        /// Example: [acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]
        /// </param>
        /// <param name="acceptTerms">
        /// Must be `true`. Creating a Signature Model accepts the terms at https://stability.ai/terms-of-service.
        /// </param>
        /// <param name="description">
        /// A description, for your own reference.<br/>
        /// Example: Short brand stingers, bright synth
        /// </param>
        /// <param name="baseModel">
        /// The model to fine-tune. Only `stable-audio-3` for now; more may be added. Can't be changed later.
        /// </param>
        /// <param name="metadata">
        /// Your own key-value pairs, returned unchanged: up to 16, with each key and value a string of up to 500 characters. Values must be text: send numbers, booleans, lists or objects as strings.<br/>
        /// Example: {"customer_ref":"campaign-42"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelCreateRequest(
            string name,
            global::System.Collections.Generic.IList<string> samplePrompts,
            bool acceptTerms,
            string? description,
            global::StabilityAI.SignatureModelCreateRequestBaseModel baseModel,
            global::System.Collections.Generic.Dictionary<string, string>? metadata)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.BaseModel = baseModel;
            this.SamplePrompts = samplePrompts ?? throw new global::System.ArgumentNullException(nameof(samplePrompts));
            this.AcceptTerms = acceptTerms;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelCreateRequest" /> class.
        /// </summary>
        public SignatureModelCreateRequest()
        {
        }

    }
}