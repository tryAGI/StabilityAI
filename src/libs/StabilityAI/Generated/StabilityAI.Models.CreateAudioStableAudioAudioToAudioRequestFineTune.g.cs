
#nullable enable

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAudioStableAudioAudioToAudioRequestFineTune
    {
        /// <summary>
        /// The ID of the Signature Model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// How much the generated audio is influenced by this Signature Model, from 0 to 2.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strength")]
        public double? Strength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioStableAudioAudioToAudioRequestFineTune" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the Signature Model.
        /// </param>
        /// <param name="strength">
        /// How much the generated audio is influenced by this Signature Model, from 0 to 2.<br/>
        /// Default Value: 1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAudioStableAudioAudioToAudioRequestFineTune(
            global::System.Guid id,
            double? strength)
        {
            this.Id = id;
            this.Strength = strength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioStableAudioAudioToAudioRequestFineTune" /> class.
        /// </summary>
        public CreateAudioStableAudioAudioToAudioRequestFineTune()
        {
        }

    }
}