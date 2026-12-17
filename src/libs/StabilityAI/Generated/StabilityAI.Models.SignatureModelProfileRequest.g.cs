
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The dataset to profile.
    /// </summary>
    public sealed partial class SignatureModelProfileRequest
    {
        /// <summary>
        /// The dataset to train on: exactly these files, and no other uploaded files. Up to 250.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelProfileRequestFile> Files { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileRequest" /> class.
        /// </summary>
        /// <param name="files">
        /// The dataset to train on: exactly these files, and no other uploaded files. Up to 250.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelProfileRequest(
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelProfileRequestFile> files)
        {
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelProfileRequest" /> class.
        /// </summary>
        public SignatureModelProfileRequest()
        {
        }

    }
}