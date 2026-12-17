
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Audio a checkpoint made from one of your sample prompts.
    /// </summary>
    public sealed partial class SignatureModelSample
    {
        /// <summary>
        /// The sample prompt this sample was made from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// A link to the sample's audio, which plays in a browser `&lt;audio&gt;` tag. It works until `url_expires_at`; get the Signature Model again for a new link.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// The audio format.<br/>
        /// Example: audio/mpeg
        /// </summary>
        /// <example>audio/mpeg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContentType { get; set; }

        /// <summary>
        /// When `url` stops working.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url_expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UrlExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelSample" /> class.
        /// </summary>
        /// <param name="prompt">
        /// The sample prompt this sample was made from.
        /// </param>
        /// <param name="url">
        /// A link to the sample's audio, which plays in a browser `&lt;audio&gt;` tag. It works until `url_expires_at`; get the Signature Model again for a new link.
        /// </param>
        /// <param name="contentType">
        /// The audio format.<br/>
        /// Example: audio/mpeg
        /// </param>
        /// <param name="urlExpiresAt">
        /// When `url` stops working.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelSample(
            string prompt,
            string url,
            string contentType,
            global::System.DateTime urlExpiresAt)
        {
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.ContentType = contentType ?? throw new global::System.ArgumentNullException(nameof(contentType));
            this.UrlExpiresAt = urlExpiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelSample" /> class.
        /// </summary>
        public SignatureModelSample()
        {
        }

    }
}