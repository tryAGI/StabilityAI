
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Only Signature Models whose `profile_status` is this value.<br/>
    /// Example: passed
    /// </summary>
    public enum ListFineTunesProfileStatus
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
    public static class ListFineTunesProfileStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListFineTunesProfileStatus value)
        {
            return value switch
            {
                ListFineTunesProfileStatus.Blocked => "blocked",
                ListFineTunesProfileStatus.Failed => "failed",
                ListFineTunesProfileStatus.Passed => "passed",
                ListFineTunesProfileStatus.Running => "running",
                ListFineTunesProfileStatus.Stale => "stale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListFineTunesProfileStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => ListFineTunesProfileStatus.Blocked,
                "failed" => ListFineTunesProfileStatus.Failed,
                "passed" => ListFineTunesProfileStatus.Passed,
                "running" => ListFineTunesProfileStatus.Running,
                "stale" => ListFineTunesProfileStatus.Stale,
                _ => null,
            };
        }
    }
}