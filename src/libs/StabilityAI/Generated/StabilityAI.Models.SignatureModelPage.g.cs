
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// A page of your Signature Models.
    /// </summary>
    public sealed partial class SignatureModelPage
    {
        /// <summary>
        /// This page's Signature Models, newest first. A page can hold fewer than `limit` even when more follow, so rely on `next_cursor`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSummary> Data { get; set; }

        /// <summary>
        /// Pass this back unchanged as `cursor`, with the same filters, to get the next page. Don't build it yourself; its format may change. `null` on the last page.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </summary>
        /// <example>0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelPage" /> class.
        /// </summary>
        /// <param name="data">
        /// This page's Signature Models, newest first. A page can hold fewer than `limit` even when more follow, so rely on `next_cursor`.
        /// </param>
        /// <param name="nextCursor">
        /// Pass this back unchanged as `cursor`, with the same filters, to get the next page. Don't build it yourself; its format may change. `null` on the last page.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModelPage(
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSummary> data,
            object nextCursor)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.NextCursor = nextCursor ?? throw new global::System.ArgumentNullException(nameof(nextCursor));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModelPage" /> class.
        /// </summary>
        public SignatureModelPage()
        {
        }

    }
}