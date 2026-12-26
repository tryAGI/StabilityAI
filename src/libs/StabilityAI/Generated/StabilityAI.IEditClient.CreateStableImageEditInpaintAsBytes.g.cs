#nullable enable

namespace StabilityAI
{
    public partial interface IEditClient
    {
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> CreateStableImageEditInpaintAsBytesAsync(

            global::StabilityAI.CreateStableImageEditInpaintRequest request,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateStableImageEditInpaintAsBytesAsStreamAsync(

            global::StabilityAI.CreateStableImageEditInpaintRequest request,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::System.IO.Stream>> CreateStableImageEditInpaintAsBytesAsStreamAsResponseAsync(

            global::StabilityAI.CreateStableImageEditInpaintRequest request,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateStableImageEditInpaintAsBytesWriteToAsync(

            global::StabilityAI.CreateStableImageEditInpaintRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<byte[]>> CreateStableImageEditInpaintAsBytesAsResponseAsync(

            global::StabilityAI.CreateStableImageEditInpaintRequest request,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateStableImageEditInpaintAsBytesAsync(
            byte[] image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            byte[]? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> CreateStableImageEditInpaintAsBytesAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.IO.Stream? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateStableImageEditInpaintAsBytesAsStreamAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.IO.Stream? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::System.IO.Stream>> CreateStableImageEditInpaintAsBytesAsStreamAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.IO.Stream? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<byte[]>> CreateStableImageEditInpaintAsBytesAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.IO.Stream? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// The memory to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> CreateStableImageEditInpaintAsBytesAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.ReadOnlyMemory<byte>? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// The memory to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<long> CreateStableImageEditInpaintAsBytesWriteToAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            string prompt,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.ReadOnlyMemory<byte>? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// The sequence to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> CreateStableImageEditInpaintAsBytesAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            string prompt,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.Buffers.ReadOnlySequence<byte>? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Inpaint<br/>
        /// Intelligently modify images by filling in or replacing specified areas with new content based<br/>
        /// on the content of a "mask" image.<br/>
        /// The "mask" is provided in one of two ways:<br/>
        ///   1. Explicitly passing in a separate image via the `mask` parameter<br/>
        ///   2. Derived from the alpha channel of the `image` parameter.<br/>
        /// ### How to use<br/>
        /// Please invoke this endpoint with a `POST` request.<br/>
        /// The headers of the request must include an API key in the `authorization` field. The body of the request must be<br/>
        /// `multipart/form-data`, and the `accept` header should be set to one of the following:<br/>
        ///   - `image/*` to receive the image in the format specified by the `output_format` parameter.<br/>
        ///   - `application/json` to receive the image encoded as base64 in a JSON response.<br/>
        /// The body of the request must include:<br/>
        /// - `image`<br/>
        /// - `prompt`<br/>
        /// Optionally, the body of the request may also include:<br/>
        /// - `mask`<br/>
        /// - `negative_prompt`<br/>
        /// - `seed`<br/>
        /// - `output_format`<br/>
        /// - `style_preset`<br/>
        /// &gt; **Note:** for more details about these parameters please see the request schema below.<br/>
        /// ### Output<br/>
        /// The resolution of the generated image will be 4 megapixels.<br/>
        /// ### Credits<br/>
        /// Flat rate of 5 credits per successful generation.  You will not be charged for failed generations.
        /// </summary>
        /// <param name="accept">
        /// Specify `image/*` to receive the bytes of the image directly. Otherwise specify `application/json` to receive the image as base64 encoded JSON.<br/>
        /// Default Value: image/*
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
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename">
        /// The image you wish to inpaint.<br/>
        /// Supported Formats:<br/>
        /// - jpeg<br/>
        /// - png<br/>
        /// - webp<br/>
        /// Validation Rules:<br/>
        /// - Every side must be at least 64 pixels<br/>
        /// - Total pixel count must be between 4,096 and 9,437,184 pixels<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="prompt">
        /// What you wish to see in the output image. A strong, descriptive prompt that clearly defines<br/>
        /// elements, colors, and subjects will lead to better results.<br/>
        /// To control the weight of a given word use the format `(word:weight)`,<br/>
        /// where `word` is the word you'd like to control the weight of and `weight`<br/>
        /// is a value between 0 and 1. For example: `The sky was a crisp (blue:0.3) and (green:0.8)`<br/>
        /// would convey a sky that was blue and green, but more green than blue.
        /// </param>
        /// <param name="negativePrompt">
        /// A blurb of text describing what you **do not** wish to see in the output image.<br/>
        /// This is an advanced feature.
        /// </param>
        /// <param name="mask">
        /// The sequence to send as the multipart 'mask' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="maskname">
        /// Controls the strength of the inpainting process on a per-pixel basis, either via a<br/>
        /// second image (passed into this parameter) or via the alpha channel of the `image` parameter.<br/>
        /// **Passing in a Mask**<br/>
        /// The image passed to this parameter should be a black and white image that represents,<br/>
        /// at any pixel, the strength of inpainting based on how dark or light the given pixel is.<br/>
        /// Completely black pixels represent no inpainting strength while completely white pixels<br/>
        /// represent maximum strength.<br/>
        /// In the event the mask is a different size than the `image` parameter, it will be automatically resized.<br/>
        /// **Alpha Channel Support**<br/>
        /// If you don't provide an explicit mask, one will be derived from the alpha channel of the `image` parameter.<br/>
        /// Transparent pixels will be inpainted while opaque pixels will be preserved.<br/>
        /// In the event an `image` with an alpha channel is provided along with a `mask`, the `mask` will take precedence.<br/>
        /// Example: ./some/image.png
        /// </param>
        /// <param name="growMask">
        /// Grows the edges of the mask outward in all directions by the specified number of pixels. The expanded area around the mask will be blurred, which can help smooth the transition between inpainted content and the original image.<br/>
        /// Try this parameter if you notice seams or rough edges around the inpainted content.<br/>
        /// &gt; Note: Excessive growth may obscure fine details in the mask and/or merge nearby masked regions.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="seed">
        /// A specific value that is used to guide the 'randomness' of the generation. (Omit this parameter or pass `0` to use a random seed.)<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="outputFormat">
        /// Dictates the `content-type` of the generated image.<br/>
        /// Default Value: png
        /// </param>
        /// <param name="stylePreset">
        /// Guides the image model towards a particular style.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        /// <remarks>
        /// import requests<br/>
        /// response = requests.post(<br/>
        ///     f"https://api.stability.ai/v2beta/stable-image/edit/inpaint",<br/>
        ///     headers={<br/>
        ///         "authorization": f"Bearer sk-MYAPIKEY",<br/>
        ///         "accept": "image/*"<br/>
        ///     },<br/>
        ///     files={<br/>
        ///         "image": open("./dog-wearing-vr-goggles.png", "rb"),<br/>
        ///         "mask": open("./mask.png", "rb"),<br/>
        ///     },<br/>
        ///     data={<br/>
        ///         "prompt": "dog wearing black glasses",<br/>
        ///         "output_format": "webp",<br/>
        ///     },<br/>
        /// )<br/>
        /// if response.status_code == 200:<br/>
        ///     with open("./dog-wearing-black-glasses.webp", 'wb') as file:<br/>
        ///         file.write(response.content)<br/>
        /// else:<br/>
        ///     raise Exception(str(response.json()))
        /// </remarks>
        global::System.Threading.Tasks.Task<long> CreateStableImageEditInpaintAsBytesWriteToAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            string prompt,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::StabilityAI.CreateStableImageEditInpaintAccept? accept = default,
            string? stabilityClientId = default,
            string? stabilityClientUserId = default,
            string? stabilityClientVersion = default,
            string? negativePrompt = default,
            global::System.Buffers.ReadOnlySequence<byte>? mask = default,
            string? maskname = default,
            double? growMask = default,
            double? seed = default,
            global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? outputFormat = default,
            global::StabilityAI.StylePreset? stylePreset = default,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}