
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Where and how to upload one file.
    /// </summary>
    public sealed partial class SignatureModelUpload
    {
        /// <summary>
        /// The filename, as sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// The HTTP method to upload with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelUploadMethodJsonConverter))]
        public global::StabilityAI.SignatureModelUploadMethod Method { get; set; }

        /// <summary>
        /// Where to upload the file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Headers to send with the upload, exactly as given.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelUploadHeaders Headers { get; set; }

        /// <summary>
        /// When the URL stops working.<br/>
        /// Example: 2026-09-21T18:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T18:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url_expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UrlExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUpload" /> class.
        /// </summary>
        /// <param name="filename">
        /// The filename, as sent.
        /// </param>
        /// <param name="url">
        /// Where to upload the file.
        /// </param>
        /// <param name="headers">
        /// Headers to send with the upload, exactly as given.
        /// </param>
        /// <param name="urlExpiresAt">
        /// When the URL stops working.<br/>
        /// Example: 2026-09-21T18:04:11.000Z
        /// </param>
        /// <param name="method">
        /// The HTTP method to upload with.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUpload(
            string filename,
            string url,
            global::StabilityAI.SignatureModelUploadHeaders headers,
            global::System.DateTime urlExpiresAt,
            global::StabilityAI.SignatureModelUploadMethod method)
        {
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Method = method;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.UrlExpiresAt = urlExpiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUpload" /> class.
        /// </summary>
        public SignatureModelUpload()
        {
        }

    }
}