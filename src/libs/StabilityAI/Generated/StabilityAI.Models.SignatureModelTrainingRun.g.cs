
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// When the latest training run was queued, started and ended. `null` before the first training run, after new uploads or a new profile, and once it's `expired`.
    /// </summary>
    public sealed partial class SignatureModelTrainingRun
    {
        /// <summary>
        /// When the training run was queued: when you started training.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("queued_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime QueuedAt { get; set; }

        /// <summary>
        /// When training started, after its wait in the queue. `null` while the run is still queued, and for a run that ended without starting. A cancel is charged when it comes more than 5 minutes after this time.<br/>
        /// Example: 2026-09-21T17:06:40.000Z
        /// </summary>
        /// <example>2026-09-21T17:06:40.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartedAt { get; set; }

        /// <summary>
        /// When the training run ended: it succeeded, failed or was cancelled. `null` while it's queued or training.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelTrainingRun" /> class.
        /// </summary>
        /// <param name="queuedAt">
        /// When the training run was queued: when you started training.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="startedAt">
        /// When training started, after its wait in the queue. `null` while the run is still queued, and for a run that ended without starting. A cancel is charged when it comes more than 5 minutes after this time.<br/>
        /// Example: 2026-09-21T17:06:40.000Z
        /// </param>
        /// <param name="endedAt">
        /// When the training run ended: it succeeded, failed or was cancelled. `null` while it's queued or training.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelTrainingRun(
            global::System.DateTime queuedAt,
            global::System.DateTime startedAt,
            global::System.DateTime endedAt)
        {
            this.QueuedAt = queuedAt;
            this.StartedAt = startedAt;
            this.EndedAt = endedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelTrainingRun" /> class.
        /// </summary>
        public SignatureModelTrainingRun()
        {
        }

    }
}