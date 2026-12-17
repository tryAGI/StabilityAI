
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// The result of the profile. `running`: the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
    /// </summary>
    public enum SignatureModelProfileStatus2
    {
        /// <summary>
        /// the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        Blocked,
        /// <summary>
        /// the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        Failed,
        /// <summary>
        /// the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        Passed,
        /// <summary>
        /// the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        Running,
        /// <summary>
        /// the profiler is checking your files. `passed`: ready to train. `blocked`: fix what `issues` lists, then profile again. `failed`: something went wrong on our end; profile again. `stale`: files were uploaded after this profile; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        Stale,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelProfileStatus2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelProfileStatus2 value)
        {
            return value switch
            {
                SignatureModelProfileStatus2.Blocked => "blocked",
                SignatureModelProfileStatus2.Failed => "failed",
                SignatureModelProfileStatus2.Passed => "passed",
                SignatureModelProfileStatus2.Running => "running",
                SignatureModelProfileStatus2.Stale => "stale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelProfileStatus2? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => SignatureModelProfileStatus2.Blocked,
                "failed" => SignatureModelProfileStatus2.Failed,
                "passed" => SignatureModelProfileStatus2.Passed,
                "running" => SignatureModelProfileStatus2.Running,
                "stale" => SignatureModelProfileStatus2.Stale,
                _ => null,
            };
        }
    }
}