
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Pass this back unchanged as `cursor`, with the same filters, to get the next page. Don't build it yourself; its format may change. `null` on the last page.<br/>
    /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
    /// </summary>
    public sealed partial class SignatureModelPageNextCursor
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}