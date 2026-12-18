
#nullable enable

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SignatureModelProfileRequestFile
    {
        /// <summary>
        /// A file uploaded to this Signature Model, by the name you uploaded it with.<br/>
        /// Example: stinger_01.wav
        /// </summary>
        /// <example>stinger_01.wav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// Optional: a description of the file, up to 1000 characters. Without captions, the Signature Model applies its sound to every prompt. To control it with a trigger word instead, start every caption with the same word, and use that word in your prompts.<br/>
        /// Example: acmelogo, bright synth stinger
        /// </summary>
        /// <example>acmelogo, bright synth stinger</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("caption")]
        public string? Caption { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileRequestFile" /> class.
        /// </summary>
        /// <param name="filename">
        /// A file uploaded to this Signature Model, by the name you uploaded it with.<br/>
        /// Example: stinger_01.wav
        /// </param>
        /// <param name="caption">
        /// Optional: a description of the file, up to 1000 characters. Without captions, the Signature Model applies its sound to every prompt. To control it with a trigger word instead, start every caption with the same word, and use that word in your prompts.<br/>
        /// Example: acmelogo, bright synth stinger
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelProfileRequestFile(
            string filename,
            string? caption)
        {
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Caption = caption;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileRequestFile" /> class.
        /// </summary>
        public SignatureModelProfileRequestFile()
        {
        }

    }
}