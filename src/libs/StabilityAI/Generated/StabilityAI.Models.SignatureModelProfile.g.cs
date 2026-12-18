
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The result of the latest profile. `null` before the first.
    /// </summary>
    public sealed partial class SignatureModelProfile
    {
        /// <summary>
        /// The result of the profile. `running`: the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelProfileStatus2JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelProfileStatus2 Status { get; set; }

        /// <summary>
        /// When the last successful profile started. `null` until a profile succeeds.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("profiled_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ProfiledAt { get; set; }

        /// <summary>
        /// Totals for the dataset. `null` until a profile finishes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelProfileSummary Summary { get; set; }

        /// <summary>
        /// Problems that stop training. Fix each one, then profile again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issues")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding> Issues { get; set; }

        /// <summary>
        /// Things worth knowing about your dataset that don't stop training.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding> Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfile" /> class.
        /// </summary>
        /// <param name="status">
        /// The result of the profile. `running`: the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </param>
        /// <param name="profiledAt">
        /// When the last successful profile started. `null` until a profile succeeds.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="summary">
        /// Totals for the dataset. `null` until a profile finishes.
        /// </param>
        /// <param name="issues">
        /// Problems that stop training. Fix each one, then profile again.
        /// </param>
        /// <param name="warnings">
        /// Things worth knowing about your dataset that don't stop training.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelProfile(
            global::StabilityAI.SignatureModelProfileStatus2 status,
            global::System.DateTime profiledAt,
            global::StabilityAI.SignatureModelProfileSummary summary,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding> issues,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding> warnings)
        {
            this.Status = status;
            this.ProfiledAt = profiledAt;
            this.Summary = summary ?? throw new global::System.ArgumentNullException(nameof(summary));
            this.Issues = issues ?? throw new global::System.ArgumentNullException(nameof(issues));
            this.Warnings = warnings ?? throw new global::System.ArgumentNullException(nameof(warnings));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfile" /> class.
        /// </summary>
        public SignatureModelProfile()
        {
        }

    }
}