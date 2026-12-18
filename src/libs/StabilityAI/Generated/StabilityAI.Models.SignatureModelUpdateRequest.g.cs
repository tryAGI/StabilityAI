
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The fields to change. Fields you leave out stay as they are.
    /// </summary>
    public sealed partial class SignatureModelUpdateRequest
    {
        /// <summary>
        /// A name for the Signature Model.<br/>
        /// Example: Acme sonic logo
        /// </summary>
        /// <example>Acme sonic logo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// A new description, or `null` to clear it.<br/>
        /// Example: Short brand stingers, bright synth
        /// </summary>
        /// <example>Short brand stingers, bright synth</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public object? Description { get; set; }

        /// <summary>
        /// Replaces all your key-value pairs: up to 16, with each key and value a string of up to 500 characters. Values must be text. `{}` clears them.<br/>
        /// Example: {"customer_ref":"campaign-42"}
        /// </summary>
        /// <example>{"customer_ref":"campaign-42"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Can only change while the Signature Model is a `draft`.<br/>
        /// Example: [acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]
        /// </summary>
        /// <example>[acme sonic logo, bright synth stinger, 5 seconds, acme sonic logo, acoustic guitar version, acme style ambient bed for a product video]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_prompts")]
        public global::System.Collections.Generic.IList<string>? SamplePrompts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUpdateRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUpdateRequest(
            string? name,
            object? description,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::System.Collections.Generic.IList<string>? samplePrompts)
        {
            this.Name = name;
            this.Description = description;
            this.Metadata = metadata;
            this.SamplePrompts = samplePrompts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUpdateRequest" /> class.
        /// </summary>
        public SignatureModelUpdateRequest()
        {
        }

    }
}