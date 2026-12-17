
#nullable enable

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SignatureModelUploadsRequestFile
    {
        /// <summary>
        /// A plain file name ending in `.wav`, `.mp3` or `.flac`, with no slashes. It can't be `.` or `..`, and names can't repeat in one request. A name that breaks these rules is a `400` `bad_request`. Use the same name when you profile.<br/>
        /// Example: stinger_01.wav
        /// </summary>
        /// <example>stinger_01.wav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// The file's exact size in bytes. Its upload URL accepts only a file of this size.<br/>
        /// Example: 1843200
        /// </summary>
        /// <example>1843200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long SizeBytes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadsRequestFile" /> class.
        /// </summary>
        /// <param name="filename">
        /// A plain file name ending in `.wav`, `.mp3` or `.flac`, with no slashes. It can't be `.` or `..`, and names can't repeat in one request. A name that breaks these rules is a `400` `bad_request`. Use the same name when you profile.<br/>
        /// Example: stinger_01.wav
        /// </param>
        /// <param name="sizeBytes">
        /// The file's exact size in bytes. Its upload URL accepts only a file of this size.<br/>
        /// Example: 1843200
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUploadsRequestFile(
            string filename,
            long sizeBytes)
        {
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.SizeBytes = sizeBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadsRequestFile" /> class.
        /// </summary>
        public SignatureModelUploadsRequestFile()
        {
        }

    }
}