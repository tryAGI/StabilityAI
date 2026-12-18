
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The files to upload.
    /// </summary>
    public sealed partial class SignatureModelUploadsRequest
    {
        /// <summary>
        /// Up to 100 files. For more, send more requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUploadsRequestFile> Files { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadsRequest" /> class.
        /// </summary>
        /// <param name="files">
        /// Up to 100 files. For more, send more requests.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUploadsRequest(
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUploadsRequestFile> files)
        {
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadsRequest" /> class.
        /// </summary>
        public SignatureModelUploadsRequest()
        {
        }

    }
}