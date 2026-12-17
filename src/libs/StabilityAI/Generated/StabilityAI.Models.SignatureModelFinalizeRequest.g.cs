
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The checkpoint to keep. Finalizing is permanent.
    /// </summary>
    public sealed partial class SignatureModelFinalizeRequest
    {
        /// <summary>
        /// The checkpoint to keep: the `id` of one of the Signature Model's `checkpoints`.<br/>
        /// Example: c1d2e3f4-0000-4000-8000-000000000001
        /// </summary>
        /// <example>c1d2e3f4-0000-4000-8000-000000000001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid CheckpointId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelFinalizeRequest" /> class.
        /// </summary>
        /// <param name="checkpointId">
        /// The checkpoint to keep: the `id` of one of the Signature Model's `checkpoints`.<br/>
        /// Example: c1d2e3f4-0000-4000-8000-000000000001
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelFinalizeRequest(
            global::System.Guid checkpointId)
        {
            this.CheckpointId = checkpointId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelFinalizeRequest" /> class.
        /// </summary>
        public SignatureModelFinalizeRequest()
        {
        }

    }
}