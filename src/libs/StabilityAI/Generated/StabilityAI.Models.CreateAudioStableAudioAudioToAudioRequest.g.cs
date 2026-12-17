
#nullable enable

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAudioStableAudioAudioToAudioRequest
    {
        /// <summary>
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// The model to use for generation.<br/>
        /// - `stable-audio-3` requires 8 credits per generation<br/>
        /// Default Value: stable-audio-3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.CreateAudioStableAudioAudioToAudioRequestModelJsonConverter))]
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? Model { get; set; }

        /// <summary>
        /// Controls the duration in seconds of the generated audio.<br/>
        /// Default Value: 190
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public double? Duration { get; set; }

        /// <summary>
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public double? Seed { get; set; }

        /// <summary>
        /// Controls the number of sampling steps.<br/>
        /// Default Value: 8
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("steps")]
        public int? Steps { get; set; }

        /// <summary>
        /// How strictly the diffusion process adheres to the prompt text (higher values make your audio closer to your prompt). Defaults to 1 if not specified.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cfg_scale")]
        public double? CfgScale { get; set; }

        /// <summary>
        /// Dictates the `content-type` of the generated audio.<br/>
        /// Default Value: mp3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::StabilityAI.JsonConverters.CreateAudioStableAudioAudioToAudioRequestOutputFormatJsonConverter))]
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// Sometimes referred to as _denoising_, this parameter controls how much influence the<br/>
        /// `audio` parameter has on the generated audio.<br/>
        /// A value of 0 would yield audio that is identical to the input.<br/>
        /// A value of 1 would be as if you passed in no audio at all.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strength")]
        public double? Strength { get; set; }

        /// <summary>
        /// The Signature Models to apply to the generation: one form field holding a JSON<br/>
        /// array of 1 to 14 items, such as<br/>
        /// `[{"id": "&lt;Signature Model ID&gt;", "strength": 0.8}]`. Each item has the `id`<br/>
        /// of a finalized Signature Model and an optional `strength` from 0 to 2 (default<br/>
        /// 1). Each ID can appear only once. They are applied in the order listed, so the same Signature Models in a<br/>
        /// different order give different audio. If any Signature Model can't be used, the<br/>
        /// whole request fails. Each Signature Model adds 2 credits to the generation.<br/>
        /// Send `fine_tunes` before `audio`: fields after the audio file are ignored.<br/>
        /// Example: [{"id":"00000000-0000-0000-0000-000000000000","strength":0.8},{"id":"11111111-1111-1111-1111-111111111111","strength":1.2}]
        /// </summary>
        /// <example>[{"id":"00000000-0000-0000-0000-000000000000","strength":0.8},{"id":"11111111-1111-1111-1111-111111111111","strength":1.2}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fine_tunes")]
        public string? FineTunes { get; set; }

        /// <summary>
        /// The audio to be used as the starting point for the generation. Send `audio` last: fields after it are ignored.<br/>
        /// Supported Formats:<br/>
        /// - mp3<br/>
        /// - wav<br/>
        /// Validation Rule:<br/>
        /// - Audio must be between 6 and 380 seconds long<br/>
        /// Example: ./some/audio.mp3
        /// </summary>
        /// <example>./some/audio.mp3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] Audio { get; set; }

        /// <summary>
        /// The audio to be used as the starting point for the generation. Send `audio` last: fields after it are ignored.<br/>
        /// Supported Formats:<br/>
        /// - mp3<br/>
        /// - wav<br/>
        /// Validation Rule:<br/>
        /// - Audio must be between 6 and 380 seconds long<br/>
        /// Example: ./some/audio.mp3
        /// </summary>
        /// <example>./some/audio.mp3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audioname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioStableAudioAudioToAudioRequest" /> class.
        /// </summary>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
        /// </param>
        /// <param name="audio">
        /// The audio to be used as the starting point for the generation. Send `audio` last: fields after it are ignored.<br/>
        /// Supported Formats:<br/>
        /// - mp3<br/>
        /// - wav<br/>
        /// Validation Rule:<br/>
        /// - Audio must be between 6 and 380 seconds long<br/>
        /// Example: ./some/audio.mp3
        /// </param>
        /// <param name="audioname">
        /// The audio to be used as the starting point for the generation. Send `audio` last: fields after it are ignored.<br/>
        /// Supported Formats:<br/>
        /// - mp3<br/>
        /// - wav<br/>
        /// Validation Rule:<br/>
        /// - Audio must be between 6 and 380 seconds long<br/>
        /// Example: ./some/audio.mp3
        /// </param>
        /// <param name="model">
        /// The model to use for generation.<br/>
        /// - `stable-audio-3` requires 8 credits per generation<br/>
        /// Default Value: stable-audio-3
        /// </param>
        /// <param name="duration">
        /// Controls the duration in seconds of the generated audio.<br/>
        /// Default Value: 190
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="steps">
        /// Controls the number of sampling steps.<br/>
        /// Default Value: 8
        /// </param>
        /// <param name="cfgScale">
        /// How strictly the diffusion process adheres to the prompt text (higher values make your audio closer to your prompt). Defaults to 1 if not specified.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated audio.<br/>
        /// Default Value: mp3
        /// </param>
        /// <param name="strength">
        /// Sometimes referred to as _denoising_, this parameter controls how much influence the<br/>
        /// `audio` parameter has on the generated audio.<br/>
        /// A value of 0 would yield audio that is identical to the input.<br/>
        /// A value of 1 would be as if you passed in no audio at all.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="fineTunes">
        /// The Signature Models to apply to the generation: one form field holding a JSON<br/>
        /// array of 1 to 14 items, such as<br/>
        /// `[{"id": "&lt;Signature Model ID&gt;", "strength": 0.8}]`. Each item has the `id`<br/>
        /// of a finalized Signature Model and an optional `strength` from 0 to 2 (default<br/>
        /// 1). Each ID can appear only once. They are applied in the order listed, so the same Signature Models in a<br/>
        /// different order give different audio. If any Signature Model can't be used, the<br/>
        /// whole request fails. Each Signature Model adds 2 credits to the generation.<br/>
        /// Send `fine_tunes` before `audio`: fields after the audio file are ignored.<br/>
        /// Example: [{"id":"00000000-0000-0000-0000-000000000000","strength":0.8},{"id":"11111111-1111-1111-1111-111111111111","strength":1.2}]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAudioStableAudioAudioToAudioRequest(
            string prompt,
            byte[] audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model,
            double? duration,
            double? seed,
            int? steps,
            double? cfgScale,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat,
            double? strength,
            string? fineTunes)
        {
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Model = model;
            this.Duration = duration;
            this.Seed = seed;
            this.Steps = steps;
            this.CfgScale = cfgScale;
            this.OutputFormat = outputFormat;
            this.Strength = strength;
            this.FineTunes = fineTunes;
            this.Audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            this.Audioname = audioname ?? throw new global::System.ArgumentNullException(nameof(audioname));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioStableAudioAudioToAudioRequest" /> class.
        /// </summary>
        public CreateAudioStableAudioAudioToAudioRequest()
        {
        }

    }
}