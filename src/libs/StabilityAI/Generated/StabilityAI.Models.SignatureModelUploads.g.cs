
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// An upload URL for each file.
    /// </summary>
    public sealed partial class SignatureModelUploads
    {
        /// <summary>
        /// One for each file, in the order you sent them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uploads")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUpload> Uploads { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploads" /> class.
        /// </summary>
        /// <param name="uploads">
        /// One for each file, in the order you sent them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelUploads(
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUpload> uploads)
        {
            this.Uploads = uploads ?? throw new global::System.ArgumentNullException(nameof(uploads));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelUploads" /> class.
        /// </summary>
        public SignatureModelUploads()
        {
        }

    }
}