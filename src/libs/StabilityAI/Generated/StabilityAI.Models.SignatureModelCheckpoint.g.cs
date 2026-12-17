
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// A snapshot of the Signature Model saved during training. Listen to each checkpoint's samples to choose the one to keep.
    /// </summary>
    public sealed partial class SignatureModelCheckpoint
    {
        /// <summary>
        /// The checkpoint's ID. Pass it to finalize to keep this checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Its place in the training run: 1 is the first checkpoint saved.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Number { get; set; }

        /// <summary>
        /// When training saved this checkpoint.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// One sample for each sample prompt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("samples")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSample> Samples { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelCheckpoint" /> class.
        /// </summary>
        /// <param name="id">
        /// The checkpoint's ID. Pass it to finalize to keep this checkpoint.
        /// </param>
        /// <param name="number">
        /// Its place in the training run: 1 is the first checkpoint saved.<br/>
        /// Example: 1
        /// </param>
        /// <param name="createdAt">
        /// When training saved this checkpoint.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="samples">
        /// One sample for each sample prompt.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelCheckpoint(
            global::System.Guid id,
            int number,
            global::System.DateTime createdAt,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSample> samples)
        {
            this.Id = id;
            this.Number = number;
            this.CreatedAt = createdAt;
            this.Samples = samples ?? throw new global::System.ArgumentNullException(nameof(samples));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelCheckpoint" /> class.
        /// </summary>
        public SignatureModelCheckpoint()
        {
        }

    }
}