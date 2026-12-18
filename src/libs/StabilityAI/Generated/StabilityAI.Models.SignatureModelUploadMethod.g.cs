
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The HTTP method to upload with.
    /// </summary>
    public enum SignatureModelUploadMethod
    {
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelUploadMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelUploadMethod value)
        {
            return value switch
            {
                SignatureModelUploadMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelUploadMethod? ToEnum(string value)
        {
            return value switch
            {
                "PUT" => SignatureModelUploadMethod.Put,
                _ => null,
            };
        }
    }
}