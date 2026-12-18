#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Get upload URLs for training data<br/>
        /// Returns an upload URL for each file. Upload each file with a single `PUT` of the whole file, sending the `headers` given. `content-length` must equal the file's `size_bytes`, so chunked or streamed uploads don't work, and an upload of any other size is refused with `403`. The URLs work for an hour. Uploading a file with the same name again replaces it.<br/>
        /// Once every file is uploaded, profile the Signature Model. After any successful request here, profile again before training, even if you upload nothing.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused, and so does one that has been `profiling` for over an hour.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModelUploads> CreateFineTuneUploadsAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelUploadsRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get upload URLs for training data<br/>
        /// Returns an upload URL for each file. Upload each file with a single `PUT` of the whole file, sending the `headers` given. `content-length` must equal the file's `size_bytes`, so chunked or streamed uploads don't work, and an upload of any other size is refused with `403`. The URLs work for an hour. Uploading a file with the same name again replaces it.<br/>
        /// Once every file is uploaded, profile the Signature Model. After any successful request here, profile again before training, even if you upload nothing.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused, and so does one that has been `profiling` for over an hour.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModelUploads>> CreateFineTuneUploadsAsResponseAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelUploadsRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get upload URLs for training data<br/>
        /// Returns an upload URL for each file. Upload each file with a single `PUT` of the whole file, sending the `headers` given. `content-length` must equal the file's `size_bytes`, so chunked or streamed uploads don't work, and an upload of any other size is refused with `403`. The URLs work for an hour. Uploading a file with the same name again replaces it.<br/>
        /// Once every file is uploaded, profile the Signature Model. After any successful request here, profile again before training, even if you upload nothing.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused, and so does one that has been `profiling` for over an hour.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="files">
        /// Up to 100 files. For more, send more requests.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModelUploads> CreateFineTuneUploadsAsync(
            global::System.Guid id,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUploadsRequestFile> files,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}