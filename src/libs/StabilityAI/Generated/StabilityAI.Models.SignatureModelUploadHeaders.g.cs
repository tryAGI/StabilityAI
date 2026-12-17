
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Headers to send with the upload, exactly as given.
    /// </summary>
    public sealed partial class SignatureModelUploadHeaders
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content-length")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContentLength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadHeaders" /> class.
        /// </summary>
        /// <param name="contentLength"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUploadHeaders(
            string contentLength)
        {
            this.ContentLength = contentLength ?? throw new global::System.ArgumentNullException(nameof(contentLength));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploadHeaders" /> class.
        /// </summary>
        public SignatureModelUploadHeaders()
        {
        }

    }
}