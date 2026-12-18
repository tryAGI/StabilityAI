
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Totals for the dataset. `null` until a profile finishes.
    /// </summary>
    public sealed partial class SignatureModelProfileSummary
    {
        /// <summary>
        /// How many files the dataset has.<br/>
        /// Example: 38
        /// </summary>
        /// <example>38</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int FileCount { get; set; }

        /// <summary>
        /// The dataset's total length, in seconds.<br/>
        /// Example: 2710
        /// </summary>
        /// <example>2710</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_duration_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double TotalDurationSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileSummary" /> class.
        /// </summary>
        /// <param name="fileCount">
        /// How many files the dataset has.<br/>
        /// Example: 38
        /// </param>
        /// <param name="totalDurationSeconds">
        /// The dataset's total length, in seconds.<br/>
        /// Example: 2710
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelProfileSummary(
            int fileCount,
            double totalDurationSeconds)
        {
            this.FileCount = fileCount;
            this.TotalDurationSeconds = totalDurationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileSummary" /> class.
        /// </summary>
        public SignatureModelProfileSummary()
        {
        }

    }
}