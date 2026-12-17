
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Your own key-value pairs, returned unchanged: up to 16, with each key and value a string of up to 500 characters. Values must be text: send numbers, booleans, lists or objects as strings.<br/>
    /// Example: {"customer_ref":"campaign-42"}
    /// </summary>
    public sealed partial class SignatureModelCreateRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}