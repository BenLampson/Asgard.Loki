# Asgard.Loki.Video.Kling

Native Kling video operations for the pure .NET SDK. This provider references Video, Infrastructure and `Microsoft.Extensions.Http`; authentication, native task states and result validation stay in this package.

| Explicit operation | Submit | Query once | Result |
| --- | --- | --- | --- |
| `KlingVideoOperation.TextToVideo` | `POST v1/videos/text2video` | `GET v1/videos/text2video/{task_id}` | Complete original task envelope and video list |
| `KlingVideoOperation.ImageToVideo` | `POST v1/videos/image2video` | `GET v1/videos/image2video/{task_id}` | Complete original task envelope and video list |
| `TextToVideoByModel` | `POST text-to-video/{model}` | `GET tasks?task_ids={id}` | Native create acknowledgement and complete task query with outputs |
| `ImageToVideoByModel` | `POST image-to-video/{model}` | Same | Complete native task and outputs |
| `OmniVideoByModel` | `POST omni-video/{model}` | Same | Complete native task and outputs |

```csharp
using System.Text.Json.Nodes;
using Asgard.Loki;
using Asgard.Loki.Video;
using Asgard.Loki.Video.Kling;

// factory, actualModel and apiKey belong to the application.
var target = new KlingVideoAdapter(factory, new KlingVideoOptions
{
    Id = "kling-text", Model = actualModel,
    Operation = KlingVideoOperation.TextToVideo,
    Authentication = KlingVideoAuthentication.ApiKey, ApiKey = apiKey
});
await using var loki = new LokiClientBuilder().AddVideo(new VideoOptions
{
    Routes = [new VideoRoute { Model = "video", Targets = [target] }]
}).Build();
var submitted = await loki.Video.SubmitAsync(new VideoTaskRequest
{
    Model = "video",
    Parameters = new JsonObject
    {
        ["prompt"] = "A paper boat on a lake.",
        ["duration"] = "5", ["mode"] = "pro", ["sound"] = "off"
    }
}, cancellationToken);
// Persist submitted.Reference if needed. Each explicit query runs once.
var current = await loki.Video.GetAsync(submitted.Reference, cancellationToken);
var originalEnvelope = current.Snapshot.Data;
```

Choose `ImageToVideo` explicitly for native `image`/`image_tail` input. Pass the original URL or raw Base64 expected by that endpoint; the SDK neither fetches inputs nor rewrites a data URI. Native duration remains a string. Unknown fields, arrays, media roles, callback URL, external task ID, watermark settings, null/false/zero and numeric precision remain intact. Parameters are copied before the first wait. For both legacy operations, target configuration supplies only `model_name`; both `model` and `model_name` are reserved in request parameters. There are no model, duration or resolution defaults. A model name or media field never switches the chosen operation.

### Kling 4.0

For Kling 4.0 set `Model = "kling-4.0"`, choose a `ByModel` operation and select `ApiKey` authentication. The adapter writes the model into the URL. Supply the original JSON body in `Parameters`. Text-to-video takes a top-level `prompt`. Image-to-video and omni-video take ordered `contents` with typed prompts and media references. Pass the native `settings` and `options` objects directly. For example, a text request can specify `{"prompt":"A sailboat turning","settings":{"aspect_ratio":"4:3","duration":5}}`. Supported fields depend on the selected operation and model. [Kling 4.0 guide](https://kling.ai/document-api/api/usage-guide/kling-4-0)

Text-to-video and omni-video support both `4:3` and `3:4` on Kling 4.0. Image-to-video takes the aspect ratio from the first frame. [Kling 4.0 guide](https://kling.ai/document-api/api/usage-guide/kling-4-0)

The create acknowledgement contains a single `data` object. Each query asks for the original system ID and requires exactly one matching `data[]` entry. Query states are `submitted`, `processing`, `succeeded` and `failed`. Future states retain their original values. A successful query exposes the full `outputs` array with at least one video URL. Output metadata, attached images, usage and unknown fields remain in the original envelope. The SDK queries one task per call. [Native task contract](https://kling.ai/document-api/api/video/4-0/text-to-video)

Authentication is explicit. `ApiKey` sends the original key as Bearer without prefix detection. For the legacy design's AK/SK authentication, set `Authentication = KlingVideoAuthentication.AccessKeyJwt`, `AccessKeyId` and `SecretAccessKey`, leaving `ApiKey` empty. Each explicit request creates one HS256 JWT with `iss`, `exp = + 1800` and `nbf = - 5`, using unpadded Base64url and the raw UTF-8 secret. The provider rechecks its time window after creating the HTTP client and fails without sending if the token is no longer valid; it does not refresh or retry. A borrowed optional `TimeProvider` supports application-controlled time. The default unversioned root is `https://api-singapore.klingai.com/`; configure another HTTPS root/region or prefix explicitly. Account permissions, regional availability and the selected model's supported fields remain upstream constraints. See official [authentication](https://kling.ai/document-api/api/get-started/authentication) and [native image-to-video documentation](https://kling.ai/document-api/api/video/2-5-turbo/image-to-video/legacy).

The complete target identity covers root, actual model, operation, authentication mode, credential digest, HTTP client, implementation and byte limits. Persisted [Video references](../Asgard.Loki.Video/README.md) reject target drift before query IO. Rotating per-request JWT timestamps do not change that identity. Legacy queries carry the system task ID in the path. Model-path operations send it in the query string. Each operation verifies the returned task ID.

Full native JSON remains in `VideoTaskSnapshot.Data`, including request/task IDs, timestamps, task errors, video IDs, all URLs/durations, watermark metadata, deduction fields and unknown members. Deduction amounts remain native values and are not converted into token counts. Legacy `submitted`, `processing`, `succeed` and `failed` map to the corresponding SDK states; future statuses stay unknown and nonterminal. An acknowledgement without a status is submitted; queries require a status. Legacy success requires a nonempty native `task_result.videos` array with a nonempty URL on every item. This validates the result carrier, not the video content itself. HTTP errors and nonzero native `code`, including HTTP 200 errors, retain original bytes/status/content type in `VideoUpstreamException`; malformed JSON/envelopes or task mismatches fail explicitly.

Defaults bound request JSON to 64 MiB and raw response/error bytes to 16 MiB. Cancellation reaches transport and is checked after complete reading and disposal. The factory and clock remain borrowed; per-call messages, responses and created clients are disposed. Configure the named HTTP client without automatic retry, hedging or redirects. The SDK adds no retry, target switching, polling service, callback receiver, URL refresh or video downloader, and never forwards credentials to returned media URLs.

Validation is offline only: independent native JSON fixtures, a separate HS256 vector and substitute HTTP handlers cover legacy operations with both authentication modes, all three model-path operations with API Key authentication, complete fields, persistent binding, task correlation, states and resource boundaries. No real Kling account, model, media processing or output content has been verified.
