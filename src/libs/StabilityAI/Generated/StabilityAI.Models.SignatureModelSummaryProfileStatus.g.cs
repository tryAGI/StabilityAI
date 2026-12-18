
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The result of the latest profile, the same as `profile.status`. `null` before the first profile. New values may be added, so handle values you don't recognize.
    /// </summary>
    public enum SignatureModelSummaryProfileStatus
    {
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Passed,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Stale,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelSummaryProfileStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelSummaryProfileStatus value)
        {
            return value switch
            {
                SignatureModelSummaryProfileStatus.Blocked => "blocked",
                SignatureModelSummaryProfileStatus.Failed => "failed",
                SignatureModelSummaryProfileStatus.Passed => "passed",
                SignatureModelSummaryProfileStatus.Running => "running",
                SignatureModelSummaryProfileStatus.Stale => "stale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelSummaryProfileStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => SignatureModelSummaryProfileStatus.Blocked,
                "failed" => SignatureModelSummaryProfileStatus.Failed,
                "passed" => SignatureModelSummaryProfileStatus.Passed,
                "running" => SignatureModelSummaryProfileStatus.Running,
                "stale" => SignatureModelSummaryProfileStatus.Stale,
                _ => null,
            };
        }
    }
}