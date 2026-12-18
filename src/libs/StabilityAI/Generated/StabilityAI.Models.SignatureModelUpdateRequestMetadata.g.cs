
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Replaces all your key-value pairs: up to 16, with each key and value a string of up to 500 characters. Values must be text. `{}` clears them.<br/>
    /// Example: {"customer_ref":"campaign-42"}
    /// </summary>
    public sealed partial class SignatureModelUpdateRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}