
#nullable enable

namespace StabilityAI
{
    /// <summary>
    /// A Signature Model: Stable Audio fine-tuned on your audio.
    /// </summary>
    public sealed partial class SignatureModel
    {
        /// <summary>
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </summary>
        /// <example>0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Example: Acme sonic logo
        /// </summary>
        /// <example>Acme sonic logo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Description { get; set; }

        /// <summary>
        /// Where the Signature Model is in its lifecycle. `draft`: ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelStatus Status { get; set; }

        /// <summary>
        /// The result of the latest profile, the same as `profile.status`. `null` before the first profile. New values may be added, so handle values you don't recognize.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("profile_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.SignatureModelProfileStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelProfileStatus ProfileStatus { get; set; }

        /// <summary>
        /// How far the latest training run got, in checkpoints saved. A failed or cancelled run keeps its count. `null` before the first training run, once training succeeds (`awaiting_selection` or `finalized`; see `checkpoints` instead), after new uploads or a new profile, and once the training data is deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("progress")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelProgress Progress { get; set; }

        /// <summary>
        /// Why the last training run or profile failed. `null` when nothing failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelError Error { get; set; }

        /// <summary>
        /// The model this Signature Model was fine-tuned from. Only `stable-audio-3` for now; more may be added.<br/>
        /// Example: stable-audio-3
        /// </summary>
        /// <example>stable-audio-3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseModel { get; set; }

        /// <summary>
        /// Your own key-value pairs, as text, returned unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The checkpoint you kept when you finalized. `null` until then.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selected_checkpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid SelectedCheckpointId { get; set; }

        /// <summary>
        /// When the Signature Model's training data is due for deletion. Soon after this time, its training data is deleted and it becomes `expired`. Some changes, such as uploading to a failed or cancelled Signature Model, move this time later. `null` while training, once finalized, and once expired.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// When the Signature Model was created.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the Signature Model was last changed.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </summary>
        /// <example>2026-09-21T17:04:11.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The prompts each checkpoint makes its samples from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_prompts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SamplePrompts { get; set; }

        /// <summary>
        /// The result of the latest profile. `null` before the first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("profile")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelProfile Profile { get; set; }

        /// <summary>
        /// When the latest training run was queued, started and ended. `null` before the first training run, after new uploads or a new profile, and once it's `expired`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("training_run")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::StabilityAI.SignatureModelTrainingRun TrainingRun { get; set; }

        /// <summary>
        /// The checkpoints of the latest training run, in order. Empty until training saves one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelCheckpoint> Checkpoints { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModel" /> class.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="name">
        /// Example: Acme sonic logo
        /// </param>
        /// <param name="description"></param>
        /// <param name="status">
        /// Where the Signature Model is in its lifecycle. `draft`: ready for uploads and a profile. `profiling`: the profiler is checking your files. `training`: a training run is in progress. `awaiting_selection`: training finished; listen to the checkpoints and finalize one. `finalized`: done, and ready to generate with. `failed`: the training run failed; see `error`. `cancelled`: you cancelled the training run. `expired`: `expires_at` passed and its training data was deleted. New values may be added, so handle values you don't recognize.
        /// </param>
        /// <param name="profileStatus">
        /// The result of the latest profile, the same as `profile.status`. `null` before the first profile. New values may be added, so handle values you don't recognize.
        /// </param>
        /// <param name="progress">
        /// How far the latest training run got, in checkpoints saved. A failed or cancelled run keeps its count. `null` before the first training run, once training succeeds (`awaiting_selection` or `finalized`; see `checkpoints` instead), after new uploads or a new profile, and once the training data is deleted.
        /// </param>
        /// <param name="error">
        /// Why the last training run or profile failed. `null` when nothing failed.
        /// </param>
        /// <param name="baseModel">
        /// The model this Signature Model was fine-tuned from. Only `stable-audio-3` for now; more may be added.<br/>
        /// Example: stable-audio-3
        /// </param>
        /// <param name="metadata">
        /// Your own key-value pairs, as text, returned unchanged.
        /// </param>
        /// <param name="selectedCheckpointId">
        /// The checkpoint you kept when you finalized. `null` until then.
        /// </param>
        /// <param name="expiresAt">
        /// When the Signature Model's training data is due for deletion. Soon after this time, its training data is deleted and it becomes `expired`. Some changes, such as uploading to a failed or cancelled Signature Model, move this time later. `null` while training, once finalized, and once expired.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="createdAt">
        /// When the Signature Model was created.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="updatedAt">
        /// When the Signature Model was last changed.<br/>
        /// Example: 2026-09-21T17:04:11.000Z
        /// </param>
        /// <param name="samplePrompts">
        /// The prompts each checkpoint makes its samples from.
        /// </param>
        /// <param name="profile">
        /// The result of the latest profile. `null` before the first.
        /// </param>
        /// <param name="trainingRun">
        /// When the latest training run was queued, started and ended. `null` before the first training run, after new uploads or a new profile, and once it's `expired`.
        /// </param>
        /// <param name="checkpoints">
        /// The checkpoints of the latest training run, in order. Empty until training saves one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SignatureModel(
            global::System.Guid id,
            string name,
            object description,
            global::StabilityAI.SignatureModelStatus status,
            global::StabilityAI.SignatureModelProfileStatus profileStatus,
            global::StabilityAI.SignatureModelProgress progress,
            global::StabilityAI.SignatureModelError error,
            string baseModel,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            global::System.Guid selectedCheckpointId,
            global::System.DateTime expiresAt,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.Collections.Generic.IList<string> samplePrompts,
            global::StabilityAI.SignatureModelProfile profile,
            global::StabilityAI.SignatureModelTrainingRun trainingRun,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelCheckpoint> checkpoints)
        {
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Status = status;
            this.ProfileStatus = profileStatus;
            this.Progress = progress ?? throw new global::System.ArgumentNullException(nameof(progress));
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.BaseModel = baseModel ?? throw new global::System.ArgumentNullException(nameof(baseModel));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.SelectedCheckpointId = selectedCheckpointId;
            this.ExpiresAt = expiresAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.SamplePrompts = samplePrompts ?? throw new global::System.ArgumentNullException(nameof(samplePrompts));
            this.Profile = profile ?? throw new global::System.ArgumentNullException(nameof(profile));
            this.TrainingRun = trainingRun ?? throw new global::System.ArgumentNullException(nameof(trainingRun));
            this.Checkpoints = checkpoints ?? throw new global::System.ArgumentNullException(nameof(checkpoints));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SignatureModel" /> class.
        /// </summary>
        public SignatureModel()
        {
        }

    }
}