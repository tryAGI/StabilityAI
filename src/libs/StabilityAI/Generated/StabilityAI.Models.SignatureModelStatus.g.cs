
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// Where the Signature Model is in its lifecycle. `draft`: ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
    /// </summary>
    public enum SignatureModelStatus
    {
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        AwaitingSelection,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Cancelled,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Draft,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Expired,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Failed,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Finalized,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Profiling,
        /// <summary>
        /// ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        Training,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SignatureModelStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SignatureModelStatus value)
        {
            return value switch
            {
                SignatureModelStatus.AwaitingSelection => "awaiting_selection",
                SignatureModelStatus.Cancelled => "cancelled",
                SignatureModelStatus.Draft => "draft",
                SignatureModelStatus.Expired => "expired",
                SignatureModelStatus.Failed => "failed",
                SignatureModelStatus.Finalized => "finalized",
                SignatureModelStatus.Profiling => "profiling",
                SignatureModelStatus.Training => "training",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SignatureModelStatus? ToEnum(string value)
        {
            return value switch
            {
                "awaiting_selection" => SignatureModelStatus.AwaitingSelection,
                "cancelled" => SignatureModelStatus.Cancelled,
                "draft" => SignatureModelStatus.Draft,
                "expired" => SignatureModelStatus.Expired,
                "failed" => SignatureModelStatus.Failed,
                "finalized" => SignatureModelStatus.Finalized,
                "profiling" => SignatureModelStatus.Profiling,
                "training" => SignatureModelStatus.Training,
                _ => null,
            };
        }
    }
}