#nullable enable

namespace StabilityAI
{
    public partial interface IStableAudioClient
    {
        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AsyncGenerationResponse> CreateAudioStableAudioAudioToAudioAsync(

            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequest request,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.AsyncGenerationResponse>> CreateAudioStableAudioAudioToAudioAsResponseAsync(

            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequest request,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AsyncGenerationResponse> CreateAudioStableAudioAudioToAudioAsync(
            string prompt,
            byte[] audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model = default,
            double? duration = default,
            double? seed = default,
            int? steps = default,
            double? cfgScale = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat = default,
            double? strength = default,
            string? fineTunes = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AsyncGenerationResponse> CreateAudioStableAudioAudioToAudioAsync(
            string prompt,
            global::System.IO.Stream audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model = default,
            double? duration = default,
            double? seed = default,
            int? steps = default,
            double? cfgScale = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat = default,
            double? strength = default,
            string? fineTunes = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.AsyncGenerationResponse>> CreateAudioStableAudioAudioToAudioAsResponseAsync(
            string prompt,
            global::System.IO.Stream audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model = default,
            double? duration = default,
            double? seed = default,
            int? steps = default,
            double? cfgScale = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat = default,
            double? strength = default,
            string? fineTunes = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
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
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AsyncGenerationResponse> CreateAudioStableAudioAudioToAudioAsync(
            string prompt,
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model = default,
            double? duration = default,
            double? seed = default,
            int? steps = default,
            double? cfgScale = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat = default,
            double? strength = default,
            string? fineTunes = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Audio-to-Audio<br/>
        /// Stable Audio transforms existing audio samples into new high-quality compositions up to six minutes<br/>
        /// long at 44.1kHz stereo using text instructions. Discover techniques for sample transformation in our<br/>
        /// [Audio to Audio Guide](https://www.stableaudio.com/user-guide/audio-to-audio) to maximize creative control.<br/>
        /// Read more about the model capabilities [here](https://stability.ai/news-updates).<br/>
        /// ### Try it out<br/>
        /// Click **Try it** to test this endpoint with your API key, or try Stable Audio for free at<br/>
        /// [stableaudio.com](https://stableaudio.com).<br/>
        /// This endpoint is asynchronous — it returns a generation `id` immediately (HTTP 202).<br/>
        /// Poll `GET /v2beta/audio/results/{id}` to retrieve the result.<br/>
        /// &gt; **Note:**<br/>
        /// &gt; - We do not allow copyrighted content to be uploaded to our platform.<br/>
        /// &gt; - Maximum request size is 100Mb.<br/>
        /// ### Credits<br/>
        /// **Stable Audio 3.0**<br/>
        /// Flat rate of 8 credits per successful generation.<br/>
        /// Each Signature Model in `fine_tunes` adds 2 credits.<br/>
        /// As always, you will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `audio/*` to receive the bytes of the audio directly. Otherwise specify `application/json` to receive the audio as base64 encoded JSON.<br/>
        /// Default Value: audio/*
        /// </param>
        /// <param name="stabilityClientId">
        /// The name of your application, used to help us communicate app-specific debugging or moderation issues to you.<br/>
        /// Example: my-awesome-app
        /// </param>
        /// <param name="stabilityClientUserId">
        /// A unique identifier for your end user. Used to help us communicate user-specific debugging or moderation issues to you. Feel free to obfuscate this value to protect user privacy.<br/>
        /// Example: DiscordUser#9999
        /// </param>
        /// <param name="stabilityClientVersion">
        /// The version of your application, used to help us communicate version-specific debugging or moderation issues to you.<br/>
        /// Example: 1.2.1
        /// </param>
        /// <param name="prompt">
        /// What you wish the output audio to be. A strong, descriptive prompt that clearly defines<br/>
        /// instruments, moods, styles, and genre will lead to better results.<br/>
        /// You can make a prompt as simple or complex as you like. Simple prompts are good for clean<br/>
        /// output audio. Complex prompts are good for adding texture and depth to the output audio.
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
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests, time<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/audio/stable-audio/audio-to-audio",<br/>
        ///     headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     files={"audio": open("./input.mp3", "rb")},<br/>
        ///     data={<br/>
        ///         "prompt": "Add a lush reverb and layer in warm ambient pads.",<br/>
        ///         "output_format": "mp3",<br/>
        ///         "duration": 30,<br/>
        ///         "strength": 0.5,<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code != 202:<br/>
        ///     raise Exception(str(response.json()))<br/>
        /// generation_id = response.json()["id"]<br/>
        /// while True:<br/>
        ///     result = requests.get(<br/>
        ///         f"https://api.stability.ai/v2beta/audio/results/{generation_id}",<br/>
        ///         headers={"authorization": f"Bearer sk-MYAPIKEY", "accept": "audio/*"},<br/>
        ///     )<br/>
        ///     if result.status_code == 202:<br/>
        ///         print("Generation in-progress, retrying in 10 seconds...")<br/>
        ///         time.sleep(10)<br/>
        ///     elif result.status_code == 200:<br/>
        ///         with open("./output.mp3", "wb") as f:<br/>
        ///             f.write(result.content)<br/>
        ///         break<br/>
        ///     else:<br/>
        ///         raise Exception(str(result.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AsyncGenerationResponse> CreateAudioStableAudioAudioToAudioAsync(
            string prompt,
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? model = default,
            double? duration = default,
            double? seed = default,
            int? steps = default,
            double? cfgScale = default,
            global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? outputFormat = default,
            double? strength = default,
            string? fineTunes = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}