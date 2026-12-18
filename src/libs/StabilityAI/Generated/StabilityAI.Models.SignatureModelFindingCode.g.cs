
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// What kind of finding this is. Issues: `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.<br/>
    /// Example: clip_too_short
    /// </summary>
    public enum SignatureModelFindingCode
    {
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        ClipTooShort,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        ClipTruncated,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        ContentBlocked,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        DatasetTooShort,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        Other,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        TooManyFiles,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        UnreadableAudio,
        /// <summary>
        /// `too_many_files`, `unsupported_format`, `unreadable_audio`, `clip_too_short`, `dataset_too_short` (too little audio in all) and `content_blocked` (the file was blocked by content screening, such as a copyrighted-music match, and can't be used for training). Warnings: `clip_truncated` (training uses only the start of the clip). `other` is a finding without a code of its own. New codes may be added, so show `message` for any code you don't recognize.
        /// </summary>
        UnsupportedFormat,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelFindingCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelFindingCode value)
        {
            return value switch
            {
                SignatureModelFindingCode.ClipTooShort => "clip_too_short",
                SignatureModelFindingCode.ClipTruncated => "clip_truncated",
                SignatureModelFindingCode.ContentBlocked => "content_blocked",
                SignatureModelFindingCode.DatasetTooShort => "dataset_too_short",
                SignatureModelFindingCode.Other => "other",
                SignatureModelFindingCode.TooManyFiles => "too_many_files",
                SignatureModelFindingCode.UnreadableAudio => "unreadable_audio",
                SignatureModelFindingCode.UnsupportedFormat => "unsupported_format",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelFindingCode? ToEnum(string value)
        {
            return value switch
            {
                "clip_too_short" => SignatureModelFindingCode.ClipTooShort,
                "clip_truncated" => SignatureModelFindingCode.ClipTruncated,
                "content_blocked" => SignatureModelFindingCode.ContentBlocked,
                "dataset_too_short" => SignatureModelFindingCode.DatasetTooShort,
                "other" => SignatureModelFindingCode.Other,
                "too_many_files" => SignatureModelFindingCode.TooManyFiles,
                "unreadable_audio" => SignatureModelFindingCode.UnreadableAudio,
                "unsupported_format" => SignatureModelFindingCode.UnsupportedFormat,
                _ => null,
            };
        }
    }
}