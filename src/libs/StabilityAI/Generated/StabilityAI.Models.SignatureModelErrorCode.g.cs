
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// `training_failed`: the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
    /// </summary>
    public enum SignatureModelErrorCode
    {
        /// <summary>
        /// the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        ProfilingFailed,
        /// <summary>
        /// the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        TrainingFailed,
        /// <summary>
        /// the training run failed. `training_timed_out`: the training run stopped responding or didn't start in time. `profiling_failed`: profiling failed on our end; profile again. New values may be added, so handle values you don't recognize.
        /// </summary>
        TrainingTimedOut,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelErrorCode value)
        {
            return value switch
            {
                SignatureModelErrorCode.ProfilingFailed => "profiling_failed",
                SignatureModelErrorCode.TrainingFailed => "training_failed",
                SignatureModelErrorCode.TrainingTimedOut => "training_timed_out",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "profiling_failed" => SignatureModelErrorCode.ProfilingFailed,
                "training_failed" => SignatureModelErrorCode.TrainingFailed,
                "training_timed_out" => SignatureModelErrorCode.TrainingTimedOut,
                _ => null,
            };
        }
    }
}