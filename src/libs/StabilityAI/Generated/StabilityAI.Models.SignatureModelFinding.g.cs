
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Something the profiler found in your dataset: an issue, which stops training, or a warning, which doesn't.
    /// </summary>
    public sealed partial class SignatureModelFinding
    {
        /// <summary>
        /// What kind of finding this is. Issues: `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.<br/>
        /// Example: clip_too_short
        /// </summary>
        /// <example>clip_too_short</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelFindingCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelFindingCode Code { get; set; }

        /// <summary>
        /// A description of the finding that you can show to people.<br/>
        /// Example: The clip is 5.0 s. Each clip must be at least 10 s.
        /// </summary>
        /// <example>The clip is 5.0 s. Each clip must be at least 10 s.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// The file the finding is about. Absent when it's about the dataset as a whole.<br/>
        /// Example: stinger_09.wav
        /// </summary>
        /// <example>stinger_09.wav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        public string? Filename { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelFinding" /> class.
        /// </summary>
        /// <param name="code">
        /// What kind of finding this is. Issues: `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.<br/>
        /// Example: clip_too_short
        /// </param>
        /// <param name="message">
        /// A description of the finding that you can show to people.<br/>
        /// Example: The clip is 5.0 s. Each clip must be at least 10 s.
        /// </param>
        /// <param name="filename">
        /// The file the finding is about. Absent when it's about the dataset as a whole.<br/>
        /// Example: stinger_09.wav
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelFinding(
            global::StabilityAI.SignatureModelFindingCode code,
            string message,
            string? filename)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Filename = filename;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelFinding" /> class.
        /// </summary>
        public SignatureModelFinding()
        {
        }

    }
}