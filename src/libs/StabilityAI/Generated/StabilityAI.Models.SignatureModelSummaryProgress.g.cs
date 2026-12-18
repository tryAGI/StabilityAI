
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// How far the latest training run got, in checkpoints saved. A failed or cancelled run keeps its count. `null` before the first training run, once training succeeds (`awaiting_selection` or `finalized`; see `checkpoints` instead), after new uploads or a new profile, and once the training data is deleted.
    /// </summary>
    public sealed partial class SignatureModelSummaryProgress
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoints_completed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CheckpointsCompleted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoints_total")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CheckpointsTotal { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelSummaryProgress" /> class.
        /// </summary>
        /// <param name="checkpointsCompleted"></param>
        /// <param name="checkpointsTotal"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelSummaryProgress(
            int checkpointsCompleted,
            int checkpointsTotal)
        {
            this.CheckpointsCompleted = checkpointsCompleted;
            this.CheckpointsTotal = checkpointsTotal;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelSummaryProgress" /> class.
        /// </summary>
        public SignatureModelSummaryProgress()
        {
        }

    }
}