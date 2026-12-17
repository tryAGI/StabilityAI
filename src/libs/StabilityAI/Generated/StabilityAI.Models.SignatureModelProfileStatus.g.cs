
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The result of the latest profile, the same as `profile.status`. `null` before the first profile. New values may be added, so handle values you don't recognize.
    /// </summary>
    public enum SignatureModelProfileStatus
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
    public static class SignatureModelProfileStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelProfileStatus value)
        {
            return value switch
            {
                SignatureModelProfileStatus.Blocked => "blocked",
                SignatureModelProfileStatus.Failed => "failed",
                SignatureModelProfileStatus.Passed => "passed",
                SignatureModelProfileStatus.Running => "running",
                SignatureModelProfileStatus.Stale => "stale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelProfileStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => SignatureModelProfileStatus.Blocked,
                "failed" => SignatureModelProfileStatus.Failed,
                "passed" => SignatureModelProfileStatus.Passed,
                "running" => SignatureModelProfileStatus.Running,
                "stale" => SignatureModelProfileStatus.Stale,
                _ => null,
            };
        }
    }
}