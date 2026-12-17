
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The model to fine-tune. Only `stable-audio-3` for now; more may be added. Can't be changed later.
    /// </summary>
    public enum SignatureModelCreateRequestBaseModel
    {
        /// <summary>
        ///
        /// </summary>
        StableAudio3,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelCreateRequestBaseModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelCreateRequestBaseModel value)
        {
            return value switch
            {
                SignatureModelCreateRequestBaseModel.StableAudio3 => "stable-audio-3",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelCreateRequestBaseModel? ToEnum(string value)
        {
            return value switch
            {
                "stable-audio-3" => SignatureModelCreateRequestBaseModel.StableAudio3,
                _ => null,
            };
        }
    }
}