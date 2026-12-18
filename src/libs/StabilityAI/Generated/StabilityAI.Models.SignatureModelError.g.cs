
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Why the last training run or profile failed. `null` when nothing failed.
    /// </summary>
    public sealed partial class SignatureModelError
    {
        /// <summary>
        /// `training_failed`: the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelErrorCode Code { get; set; }

        /// <summary>
        /// A description of what went wrong that you can show to people.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelError" /> class.
        /// </summary>
        /// <param name="code">
        /// `training_failed`: the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
        /// </param>
        /// <param name="message">
        /// A description of what went wrong that you can show to people.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelError(
            global::StabilityAI.SignatureModelErrorCode code,
            string message)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelError" /> class.
        /// </summary>
        public SignatureModelError()
        {
        }

    }
}