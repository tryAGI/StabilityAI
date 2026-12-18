#nullable enable

namespace StabilityAI
{
    public partial interface IFineTuningClient
    {
        /// <summary>
        /// Profile the dataset<br/>
        /// Sets the dataset to exactly the files listed, then checks it. Profiling isn't charged.<br/>
        /// The profiler checks each file's format and length. The Signature Model is `profiling` until it finishes, then back to `draft`, with the dataset's totals in `profile.summary`, any `issues` and `warnings`, and `profile.status`:<br/>
        /// - `passed`: the dataset is ready to train.<br/>
        /// - `blocked`: fix what `profile.issues` lists (upload replacements, or leave files out), then profile again.<br/>
        /// - `failed`: something went wrong on our end; profile again.<br/>
        /// If a listed file was never uploaded, the response is a `400` `dataset_files_missing` and nothing is profiled. `details.filenames` names up to 100 of the missing files, and `details.missing_count` counts them all.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused. If one has been `profiling` for over an hour, profile again: the stuck profile is dropped and a new one starts.<br/>
        /// Send one profile request at a time. If two overlap, one may profile the other's files. A `500` may mean profiling started anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> ProfileFineTuneAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelProfileRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Profile the dataset<br/>
        /// Sets the dataset to exactly the files listed, then checks it. Profiling isn't charged.<br/>
        /// The profiler checks each file's format and length. The Signature Model is `profiling` until it finishes, then back to `draft`, with the dataset's totals in `profile.summary`, any `issues` and `warnings`, and `profile.status`:<br/>
        /// - `passed`: the dataset is ready to train.<br/>
        /// - `blocked`: fix what `profile.issues` lists (upload replacements, or leave files out), then profile again.<br/>
        /// - `failed`: something went wrong on our end; profile again.<br/>
        /// If a listed file was never uploaded, the response is a `400` `dataset_files_missing` and nothing is profiled. `details.filenames` names up to 100 of the missing files, and `details.missing_count` counts them all.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused. If one has been `profiling` for over an hour, profile again: the stuck profile is dropped and a new one starts.<br/>
        /// Send one profile request at a time. If two overlap, one may profile the other's files. A `500` may mean profiling started anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StabilityAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.AutoSDKHttpResponse<global::StabilityAI.SignatureModel>> ProfileFineTuneAsResponseAsync(
            global::System.Guid id,

            global::StabilityAI.SignatureModelProfileRequest request,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Profile the dataset<br/>
        /// Sets the dataset to exactly the files listed, then checks it. Profiling isn't charged.<br/>
        /// The profiler checks each file's format and length. The Signature Model is `profiling` until it finishes, then back to `draft`, with the dataset's totals in `profile.summary`, any `issues` and `warnings`, and `profile.status`:<br/>
        /// - `passed`: the dataset is ready to train.<br/>
        /// - `blocked`: fix what `profile.issues` lists (upload replacements, or leave files out), then profile again.<br/>
        /// - `failed`: something went wrong on our end; profile again.<br/>
        /// If a listed file was never uploaded, the response is a `400` `dataset_files_missing` and nothing is profiled. `details.filenames` names up to 100 of the missing files, and `details.missing_count` counts them all.<br/>
        /// Works while the Signature Model is a `draft`. A `failed` or `cancelled` one goes back to `draft` first, even if the files are then refused. If one has been `profiling` for over an hour, profile again: the stuck profile is dropped and a new one starts.<br/>
        /// Send one profile request at a time. If two overlap, one may profile the other's files. A `500` may mean profiling started anyway, in which case a retry returns `409`; get the Signature Model to check.
        /// </summary>
        /// <param name="id">
        /// The Signature Model's ID.<br/>
        /// Example: 0b6f3c1e-8a4d-4c1f-9d61-2f7a4c1e0b6f
        /// </param>
        /// <param name="files">
        /// The dataset to train on: exactly these files, and no other uploaded files. Up to 250.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::StabilityAI.SignatureModel> ProfileFineTuneAsync(
            global::System.Guid id,
            global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelProfileRequestFile> files,
            global::StabilityAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}