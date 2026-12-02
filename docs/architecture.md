# Asgard.Loki Architecture Specification

## Unified image generation factory and handlers

The Image capability owns `LokiImageProvider`, `LokiImageModel`, `LokiImageUpstreamProvider`, `LokiImageFactory`, `LokiImageClient` and unified request/result contracts. A public model contains multiple complete targets: server, actual model, independent key, HTTP policy and an explicitly selected reusable handler. A handler object or registered name is resolved when the factory snapshots registration. Default selection is thread-safe round-robin independently per built client and public model; custom selectors are borrowed. One selected target is invoked once. No parameter filtering, retries, hedging, failover or model-name/hostname protocol detection occurs.

Supplier packages implement `ILokiImageGenerationHandler`, normally by deriving from `LokiImageGenerationHandler` and bridging an existing native adapter. Mapping stays supplier-owned, with no supplier-to-supplier references. Explicit optional unified fields require both a reliable handler mapping and a model/target parameter rule. Unknown support, unsupported values and native-extension collisions fail locally. Omission preserves native defaults. Exact Count does not become a maximum; Ark only maps Count=1 to explicit single-image mode. Full native calls pin ProviderId and bypass unified rules while retaining native contract checks. A singleton handler stores no invocation-specific model, credentials or request data.

`ImageOptions.GenerationFactory` adds `.Image.Generation` alongside the existing Image API. There is no ambiguous new GenerateAsync overload, so existing target-typed calls, streams and editing routes remain source compatible. Exact HTTP response bytes/status/media type are optionally attached to existing results without changing their constructors; the bundled unified generation handlers populate them. Unified results retain original JSON and original-order image views, preserve individual failures and distinguish partial success, no-image and task states.

The optional `ILokiImageTaskHandler` performs one caller-driven query. Ali's modern asynchronous handler reuses its native task client and references. A serializable reference binds the original public route, complete target fingerprint, native ID and native reference. Server/model/key/HTTP-policy/handler or operation changes invalidate queries; target reordering does not. Unknown status, HTTP 200 or a URL never establishes task success. There is no persistent runtime, polling loop or callback host.

Explicit image-content retrieval is owned by Image and uses the capability-independent bounded HTTP reader. Image therefore directly references Abstractions, Infrastructure and Microsoft.Extensions.Http; the entry still references only Abstractions and sibling capabilities stay independent. Binary/Base64/URL carriers become bytes only when requested, without image transformation or disk writes. Independent content clients never receive generation keys and must disable transport credentials/redirects. Content failure does not erase the original result or trigger another generation. Borrowed factories, handlers and selectors remain application-owned. See [image generation contracts and complete usage](image-generation.md).

```mermaid
classDiagram
    LokiImageFactory --> LokiImageProvider : freezes registration
    LokiImageProvider "1" *-- "*" LokiImageModel
    LokiImageModel "1" *-- "*" LokiImageUpstreamProvider
    LokiImageUpstreamProvider --> ILokiImageGenerationHandler : object or registered name
    LokiImageFactory --> LokiImageClient : creates
    LokiImageClient --> ILokiImageProviderSelector : selects one complete target
    LokiImageClient --> LokiImageGenerationRequest : snapshots
    LokiImageClient --> ILokiImageGenerationHandler : fixed invocation
    LokiImageGenerationHandler ..|> ILokiImageGenerationHandler
    OpenAiImageGenerationHandler --|> LokiImageGenerationHandler
    OpenAiImageGenerationHandler --> OpenAiImageAdapter : existing native contract
    VolcengineImageGenerationHandler --|> LokiImageGenerationHandler
    VolcengineImageGenerationHandler --> VolcengineImageAdapter
    AliImageTaskGenerationHandler ..|> ILokiImageTaskHandler
    AliImageTaskGenerationHandler --> AliImageTaskClient : submit or query once
    LokiImageClient --> LokiImageTaskReference : fixed target fingerprint
    LokiImageClient --> LokiImageGenerationResult
    LokiImageGenerationResult --> ImageGenerationResult : original JSON and HTTP bytes
    LokiImageClient --> LokiImageContentReader : explicit bytes
    LokiImageContentReader --> HttpBodyReader : bounded independent GET
```

## Native LLM output-format policy

`LlmTarget.AllowedOutputFormats` is an optional per-SDK-protocol declaration on the complete upstream target. It is owned by the LLM capability and introduces no dependency on supplier or Conversion packages. The registry validates known single protocol keys and exact format names, deep-copies the map/lists into read-only snapshots and sorts them for stable serialization. Null, an empty map and missing protocol entries remain undeclared; an empty protocol list rejects explicit formats. Null is omitted from serialization, preserving previous default target fingerprint bytes. Equivalent declarations compare by canonical serialized target values across routes; changed declarations invalidate the existing full-target Session fingerprint.

```mermaid
classDiagram
    LlmTarget --> LlmProtocol : AllowedOutputFormats keys
    LlmConfiguration --> LlmOutputFormats : validate and freeze declarations
    LlmConfiguration --> LlmTarget : immutable canonical target
    LlmInvocation --> LlmOutputFormats : validate selected and actual bound target
    LlmInvocation --> ILlmSessionStore : explicit first-binding coordination
    BoundResponsesWebSocketConnection --> LlmOutputFormats : validate response.create snapshot
    LlmOutputFormats --> LlmTarget : inspect explicit native format intent
    LlmInvocation --> ILlmProvider : invoke only after validation
```

Protocol clients freeze original JSON before their first Session wait and pass that snapshot to target resolution. Selection uses the existing protocol/optional-operation candidates, never format-based filtering. The selected candidate is checked before a new binding is created; the actual coordinated/existing target is checked again before adapter invocation. A race may return another call's binding, which must satisfy its own format policy or fail without switching targets. Responses WebSocket captures the same frozen target and checks each response.create before asynchronous send. No default format, schema conversion, prompt repair, field deletion, retry, protocol switch or fallback is introduced.

Known envelope readers cover Chat/Responses, Claude Messages, Gemini legacy/modern text settings, native Ollama Chat/generate, Bedrock Converse, Cohere v1 Chat and Workers AI text. Responses checks standard text.format and the existing Perplexity native root response_format independently, without moving fields or choosing precedence; shared syntax does not certify either envelope for other suppliers. Readers classify only explicit native output settings, preserve Schema objects/strings and unknown data, and do not inspect tool input schemas. Unsupported protocol declaration keys fail registration. Explicit malformed/null format envelopes fail under an active declaration; omitted formats do not assert upstream defaults. Text/FIM, compaction, Realtime/media, native Nova, Hunyuan and Spark remain outside this policy. Direct adapter calls remain caller-owned and bypass SDK validation.

On converting providers, the target map constrains the public SDK protocol envelope only. Existing `LlmConversionOptions.TargetSettings.AllowedOutputFormats` independently constrains the final emitted native request and keeps its strict diagnostics even with loss consent. There is no implicit access from core LLM to supplier or conversion implementation details. Format declarations do not certify supplier/model/account support, schema dialect validity or returned-output enforcement. See [native format contracts and examples](llm-output-formats.md).

## Native Zhipu v4 Image

`Image.Zhipu` depends only on Image, Infrastructure and standard HTTP factory support. ZhipuImageAdapter implements existing generation routes with an explicit complete v4 endpoint/model/independent Bearer key. It snapshots native root parameters before I/O and preserves quality/size/false watermark/user identity and unknown fields without a model catalog or defaults. It does not reference another provider or capability, perform v3 signing, infer async/SSE operations or download result URLs.

The original result retains created zero/null/absence, content_filter, request_id, extendParam, usage and image aliases. Explicit GeneratedImage views prefer nonempty url over image_url and b64_json over b64_image while keeping every canonical/alias field unchanged in item Data. Empty arrays and native filter-only omitted/null data retain their exact original shape and produce no invented images/timestamps. Native errors and HTTP failures keep complete original bytes. UTF-8/duplicate-field, byte/declared-length and owned disposal checks precede result delivery; borrowed factory stays application-owned. No filtering pipeline, billing arithmetic, target fallback or generic coordinator is added.

```mermaid
classDiagram
ZhipuImageAdapter ..|> IImageGenerationAdapter
ZhipuImageAdapter --> ZhipuImageOptions : explicit native v4 target
ZhipuImageAdapter --> ZhipuImagePayload : frozen native root values
ZhipuImageAdapter --> ZhipuImageJson : original carriers and filter metadata
ZhipuImageAdapter --> HttpBodyReader : original complete bytes
ZhipuImageAdapter --> ImageGenerationResult : full native JSON
ImageGenerationResult --> GeneratedImage : preserved canonical/alias views
```

## Native xAI JSON image editing

`Image.XAI` references only Image, Infrastructure and standard HTTP factory support. XaiImageEditAdapter implements existing IImageEditAdapter and uses existing independent EditRoutes. It has no generation implementation or Image.OpenAI dependency: xAI complete generation is an independently verified compatible configuration of the existing adapter. This avoids a generation-only brand wrapper while giving the genuinely distinct xAI edit JSON its own supplier implementation.

Model/prompt remain bound and raw image.url or ordered images[].url/file_id references preserve optional type/extensions without renaming them to OpenAI image_url. Exactly one explicit root carrier and one source per reference are required, so no source is discarded or chosen by priority. Opaque existing file IDs are model inputs only; the SDK does not resolve/manage files or fetch/convert image data. Target model/endpoint/key are explicit, parameters freeze before factory creation, and no native defaults are invented. Complete original data[]/MIME/revision/usage/null/unknown values survive. Raw HTTP/API errors use the editing exception and retain arbitrary error bytes. Byte/length/encoding checks and disposal finish before returning results. Multipart and optional editing SSE fail without I/O or touching borrowed uploads. No capability interfaces or coordination layers change.

```mermaid
classDiagram
XaiImageEditAdapter ..|> IImageEditAdapter
XaiImageEditAdapter --> XaiImageEditOptions : fixed native edit endpoint/model/key
XaiImageEditAdapter --> XaiImageEditPayload : original single/multiple references
XaiImageEditAdapter --> XaiImageJson : original data and edit errors
XaiImageEditAdapter --> HttpBodyReader : raw bytes and EOF
XaiImageEditAdapter --> ImageGenerationResult : full native result
class ExistingGeneration["Image.OpenAI compatible xAI generation profile"]
ExistingGeneration ..|> IImageGenerationAdapter
```

## Explicit compatible xAI image-generation profile

Complete xAI generations use the existing Image.OpenAI adapter with an independently configured native root/model/Bearer identity, no organization/project headers and no body defaults or field mapping. Independent offline whole-wire/result/error vectors cover URL/Base64, nullable fields, original MIME/revision/usage and exact integers. There is no new generation wrapper, provider dependency or automatic upstream detection. This profile establishes complete JSON generation only; xAI edits have a distinct image.url/images[].url JSON input contract and cannot reuse the existing OpenAI reference/multipart validation unchanged. Image SSE and deferred image operations are not implied by this compatibility profile.

## Native SiliconFlow Image

`Image.SiliconFlow` references only Image, Infrastructure and HTTP factory support. SiliconFlowImageAdapter implements existing generation routes with an explicit native endpoint/model/Bearer key. Original image_size, batch_size, image references and settings pass unchanged, including explicit zero and unknown fields; no OpenAI size/n or model-default inference occurs. The independent native images/timings/seed envelope remains in complete Data, with original images[].url item views. It is not replaced by an OpenAI data array, created timestamp or usage estimate. The native result shape is why this provider cannot be represented by merely relabeling the existing OpenAI response adapter.

HTTP and native code/message errors retain original bodies, including plaintext or message-only error formats. Known image envelope validation and strict byte/length/JSON checks precede delivery. Empty native arrays stay empty and counts are not fabricated. Unsupported stream calls fail before I/O; no synthesis, polling, media download or cross-capability provider dependency is introduced. The application owns the borrowed factory and handler policies; per-call HTTP resources are disposed before publication.

```mermaid
classDiagram
SiliconFlowImageAdapter ..|> IImageGenerationAdapter
SiliconFlowImageAdapter --> SiliconFlowImageOptions : explicit complete target
SiliconFlowImageAdapter --> SiliconFlowImagePayload : original native fields
SiliconFlowImageAdapter --> SiliconFlowImageJson : original images envelope
SiliconFlowImageAdapter --> HttpBodyReader : raw bytes and EOF
SiliconFlowImageAdapter --> ImageGenerationResult : original timings/seed and image views
```

## Native MiniMax Image

`Image.MiniMax` depends only on Image, Infrastructure and standard HTTP factory support. MiniMaxImageAdapter implements existing generation routes against one explicit native image_generation endpoint, model and independent Bearer key. Native prompt/extra root parameters, subject references and exact scalar values are snapshotted before factory creation/await. There is no cross-capability provider reference, native-default model, size/aspect conversion, response-format alias rewrite, download or generic task coordinator.

The original complete result preserves metadata, base_resp, image arrays and extensions. Nonzero native status is an ImageUpstreamException even on HTTP 200; malformed/missing native status/data cannot succeed. Explicit GeneratedImage views retain each original JSON string item: URL entries followed by Base64 entries, independently ordered and never zipped or guessed to represent the same image. Empty native output remains empty with original failure counts. Decode is caller-driven. Original JSON is never replaced by an invented data array, timestamp, usage or arithmetic. Only complete JSON is supported; stream entry/stream=true fail before I/O. Raw byte/length/encoding and owned disposal checks precede result publication; borrowed factory remains caller-owned.

```mermaid
classDiagram
MiniMaxImageAdapter ..|> IImageGenerationAdapter
MiniMaxImageAdapter --> MiniMaxImageOptions : fixed native endpoint/model/key
MiniMaxImageAdapter --> MiniMaxImagePayload : frozen prompt and native extras
MiniMaxImageAdapter --> MiniMaxImageJson : native status and original carriers
MiniMaxImageAdapter --> HttpBodyReader : original complete bytes and EOF
MiniMaxImageAdapter --> ImageGenerationResult : complete original JSON
ImageGenerationResult --> GeneratedImage : independent original string views
```

## Native resource-scoped Vertex Image

`Image.GoogleVertex` references only Image, Infrastructure and standard HTTP support. It has no reference to Image.Google, LLM.GoogleVertex or Video.GoogleVertex. GoogleVertexImageAdapter uses existing generation routes plus directly owned complete native requests. The API-Key constructor explicitly accepts a full Google project/location resource or Express publisher resource; the token-source constructor requires a full project resource and stable principal. Root/version/region/resource are explicit and never selected from model names. Mixed key/principal options fail before I/O. The application owns authentication discovery/login/refresh, token source, factory and optional clock.

Each Bearer operation obtains one same-principal immutable token and checks source identity and expiry before sending, including after factory creation. Token expiry after an authorized request does not invalidate the original response. Source configuration drift and cancellation remain checked before delivery. API Key uses x-goog-api-key and never a credential URL; quota project is explicit. Default authentication/quota identities are rejected. JSON and original SSE preserve native images, history/signatures, safety outcomes, unknown fields and usage. Candidate terminal/EOF/disposal boundaries stay provider-local; no generic media coordinator or automatic tool execution is added. Retired Vertex Imagen3/4 predict endpoints are excluded by their official 2026-06-30 discontinuation dates, independently verified on 2026-10-20; this does not change retained Veo calls.

```mermaid
classDiagram
GoogleVertexImageAdapter ..|> IImageGenerationAdapter
GoogleVertexImageAdapter --> VertexImageHttp : explicit resource and constructor auth profile
VertexImageHttp --> IGoogleVertexImageTokenSource : borrowed only for Bearer
IGoogleVertexImageTokenSource --> GoogleVertexImageAccessToken : principal and expiry assertions
VertexImageHttp --> HttpBodyReader : original bytes and EOF
GoogleVertexImageAdapter --> VertexImageSse : native frames and delayed terminals
VertexImageSse --> VertexImageLifecycle : candidate and block outcomes
VertexImageSse --> SseReader : framing only
GoogleVertexImageAdapter --> ImageGenerationResult : original JSON plus native image views
```

## Native Gemini Image provider

`Image.Google` depends only on Image, Infrastructure and standard HTTP factory support. `GoogleImageAdapter` implements existing generation routes and directly owned complete native requests. Native generateContent and streamGenerateContent methods bind a configured unprefixed model ID, version root and independent x-goog-api-key. Full contents/history, image inputs, signed parts and native settings stay untouched; there is no LLM provider dependency, automatic protocol conversion, output-modality default, tool execution or image fetching. Common prompt requests build native user contents; direct native PublicModel is metadata only.

Results retain all native candidate/safety/usage data and use preserved Image views for inline image payloads. Native safety/no-image reasons are outcomes; HTTP/API errors retain complete error bodies. Every observed candidate must finish or a native prompt block must occur. Omitted ProtoJSON candidate index means native zero; explicit indices stay associated. Terminals and later usage wait for EOF and ownership checks. No fabricated completion or automatic continuation. Imagen predict in Gemini API is excluded after official retirement verification on 2026-10-20; this does not classify Vertex Imagen or add unpinned APIs.

```mermaid
classDiagram
GoogleImageAdapter ..|> IImageGenerationAdapter
GoogleImageAdapter --> GoogleImageHttp : fixed native target
GoogleImageAdapter --> GoogleImagePayload : whole request snapshot
GoogleImageAdapter --> GoogleImageSse : original native frames
GoogleImageSse --> GoogleImageLifecycle : candidate and block endings
GoogleImageSse --> SseReader : framing only
GoogleImageAdapter --> ImageGenerationResult : original JSON plus native image views
```

## Native Ali Image provider and preserved image views

`Image.Ali` references only Image, Infrastructure and standard HTTP factory support. `AliImageAdapter` implements existing prompt-based generation plus directly owned native JSON/SSE calls. The fixed multimodal service stays independent of explicitly configured `AliImageTaskClient` async image-generation, text2image and image2image submission services. Task GET is one explicit call and verifies a complete target fingerprint and returned native ID; no dependency on Video, generic task coordinator or background poller is introduced. Regional/workspace root, actual model and credential identity are explicit.

`ImageGenerationResult` keeps its existing constructor and original `Data`; an additive constructor accepts an independently snapshotted provider image list. `GeneratedImage` similarly offers explicit native URL/Base64 projections while retaining each original item JSON. Empty native image lists support legitimate text-only Ali output and never fall back to invented OpenAI data. No image or protocol is converted. SSE retains original cumulative usage and text/image deltas; each observed choice must stop, with indexed/positional correlation kept consistent. Intermediate finished flags do not terminate. Terminal frames wait for full EOF and owned resource disposal. Async interleave stays native JSON/task behavior and never silently starts SSE.

```mermaid
classDiagram
class ImageCore["Asgard.Loki.Image"]
class AliProvider["Asgard.Loki.Image.Ali"]
class Infrastructure["Asgard.Loki.Infrastructure"]
AliProvider ..> ImageCore
AliProvider ..> Infrastructure
AliImageAdapter ..|> IImageGenerationAdapter
AliImageAdapter --> AliImageHttp
AliImageAdapter --> AliImageSse
AliImageTaskClient --> AliImageHttp
AliImageTaskClient --> AliImageTaskReference : complete target binding
AliImageTask --> GeneratedImage : original item views
AliImageSse --> SseReader : framing only
ImageGenerationResult --> GeneratedImage : preserved native projections
```

## Native Ark Image provider

`Image.Volcengine` references only Image, Infrastructure and standard HTTP factory support. VolcengineImageAdapter implements existing IImageGenerationAdapter for prompt-based native generation and original scalar/array image input. Separate directly owned GenerateNativeAsync/StreamNativeAsync accept VolcengineNativeImageRequest for complete supplier JSON, including the concrete native layer-decomposition operation that may omit prompt. This keeps common ImageGenerationRequest prompt validation intact and adds no generic coordinator or new route mode. Direct native PublicModel is only metadata; it does not perform public route selection. Fixed target model/root/Bearer remain bound and independent from LLM/Video.

```mermaid
classDiagram
IImageGenerationAdapter <|.. VolcengineImageAdapter
VolcengineImageAdapter --> VolcengineImageOptions : complete target
VolcengineImageAdapter --> VolcengineNativeImageRequest : direct original JSON, optional native prompt
VolcengineImageAdapter --> ArkImagePayload : frozen native JSON
VolcengineImageAdapter --> ArkImageJson : whole errors versus data item outcomes
VolcengineImageAdapter --> ArkImageSse : Ark-local event lifecycle
ArkImageSse --> SseReader : framing only
VolcengineImageAdapter --> ArkImageReadStream : raw byte and length boundary
VolcengineImageAdapter --> HttpBodyReader : full original HTTP bytes
```

No image references are downloaded, opened as paths or normalized into multipart. Unknown parameters, exact integers, null/false/zero, tools and group/layer fields remain original; actual native model always comes from the fixed target. Returned model may resolve an endpoint to a version and stays unchanged in Data. Root native errors use ImageUpstreamException; original data[].error items coexist with successful images, preserving all native model/geometry/usage/unknown fields without arithmetic or overall-success normalization.

SSE uses native partial_succeeded/partial_failed and a payload-free completed summary; image_index identity is preserved and invalid/duplicate indices fail. Per-image failure does not become a whole-stream error. Single-image result+normal EOF can end without a summary; no completed event is invented. Group mode retains partial outcomes incrementally, then requires its native summary or documented terminating internal service failure, without promising max_images outputs. Summary/held single-image frames wait for EOF, raw byte/length checks and all HTTP resource disposal. Original SSE identity and unknown events remain untouched; native complete JSON does not become synthetic SSE. Request bytes freeze before client creation/enumeration, stream instances reject replay and borrowed factories/targets remain application-owned. No task IDs/polling/callbacks/media downloads/tool execution/billing/model catalogs or shared LLM/Audio/Video state. Independent fake-HTTP vectors verify wire and ownership only; real model/feature/pixel/live acceptance remains unverified.

## Explicit standard Image protocol reuse

The existing Image.OpenAI generation and separate JSON/multipart edit adapters can be configured for an explicitly selected upstream with identical standard paths, Bearer authentication and native JSON/SSE contracts. Separate Id/root/actual model/key/client settings identify each target, and organization/project headers remain opt-in. Protocol compatibility is not inferred from a brand/hostname/model or route placeholder. This adds no supplier class, dependency edge, shared coordinator or automatic conversion. Different authentication/path templates or supplier envelopes do not become compatible by configuration alone. Independent profile tests verify complete original wire/result/event snapshots and borrowed upload ownership through the existing public Image routes; live target/model acceptance remains separate.

## Native Midjourney proxy Image

`Image.Midjourney` references only Image, Infrastructure and standard HTTP support. `MidjourneyImageClient` executes explicit native image operations against a caller-selected unofficial proxy. It does not implement a forwarding server or manufacture synchronous generation results from asynchronous acknowledgements. The supplier client is directly owned by the application, with no Image/Video coordination layer or dependency on Video.Midjourney.

```mermaid
classDiagram
MidjourneyImageClient --> MidjourneyImageOptions : complete proxy target
MidjourneyImageClient --> MidjourneyImageOperation : explicit retained native operation
MidjourneyImageClient --> MidjourneyImageHttp : one native HTTP exchange
MidjourneyImageHttp --> HttpBodyReader : bounded raw bytes and EOF
MidjourneyImageClient --> MidjourneyImageSubmission : native task acknowledgement
MidjourneyImageClient --> MidjourneyImageTaskReference : persistent complete-target binding
MidjourneyImageClient --> MidjourneyImageTask : single original task
MidjourneyImageClient --> MidjourneyImageTaskList : original array and ID association
MidjourneyImageSubmission --|> MidjourneyImageResponse
MidjourneyImageTask --|> MidjourneyImageResponse
MidjourneyImageTaskList --|> MidjourneyImageResponse
MidjourneyImageResponse --> MidjourneyImageHttpResponse : actual status and original bytes
```

Native JSON is frozen before IO. Task/parent/button/index/mask associations and unknown values remain untouched; no prompt parsing, model/speed inference, reindexing or media conversion occurs. Task submission codes1/21/22, input-upload URL arrays and seed/queued-seed results use separate interpretation. A seed GET can cause native seed work upstream; the SDK issues one explicit request and does not infer completion or auto-create references. Root/API failures retain original HTTP bytes/status/type.

References bind original IDs to the full root, explicit credential/anonymous identity, adapter implementation, client and transport bounds, and survive reconstruction of the same configuration. Single and batch queries reject drift before IO. Batch results retain native order and associate by actual ID; missing tasks are not fabricated and unrelated/duplicate returned IDs fail. Only known native terminal states complete tasks; progress100, MODAL and unknown states remain nonterminal. Description/shortened text can succeed without an image. Raw task image references do not imply generated artifacts. Complete byte/length/EOF/disposal/cancellation checks precede all delivery. No local task DB, automatic polling/retry, callback host, media proxy/download, Discord/account service, independent file manager or billing is introduced.

## Native Replicate Image

`Image.Replicate` references only Image, Infrastructure and standard HTTP support. `ReplicateImageAdapter` implements existing generation and JSON editing routes with an explicit owner/name model resource and independent Bearer target. The native `PredictAsync` entry accepts complete root/input JSON and returns a supplier-owned `ReplicateImagePrediction`; `PublicModel` is metadata only. No capability interface or cross-capability dependency is added.

```mermaid
classDiagram
IImageGenerationAdapter <|.. ReplicateImageAdapter
IImageEditAdapter <|.. ReplicateImageAdapter
ReplicateImageAdapter --> ReplicateImageOptions : complete native target
ReplicateImageAdapter --> ReplicateNativeImageRequest : complete root and input JSON
ReplicateImageAdapter --> ReplicateImagePayload : frozen bytes
ReplicateImageAdapter --> ReplicateImageHttp : one explicit POST
ReplicateImageHttp --> HttpBodyReader : bounded complete result
ReplicateImageHttp --> BorrowedStreamContent : single model-input upload
ReplicateImageAdapter --> ReplicateImagePrediction : original snapshot at any status
ReplicateImageAdapter --> ReplicateImageInput : original upload confirmation
ReplicateImagePrediction --> ImageGenerationResult : explicit native success only
```

Native `Prefer: wait` may return pending. The prediction snapshot retains original ID/status/error/output, partial artifacts, timestamps, metrics, URLs, input and unknown fields. Only exact native known states are terminal; successful completed extraction requires succeeded and no error. Public complete-result entry points reject pending/failed states with original bytes/status/content type rather than silently publishing completion. No extra GET, poller, cancellation request or fallback is performed. Scalar/array string output views preserve original string JSON; unknown shapes and removed output remain in full Data.

The explicit `UploadImageInputAsync` operation sends exactly one native multipart content part and returns complete upload metadata plus its original URL. The application explicitly references that URL in a later JSON edit/prediction; no generic file manager, automatic upload/prediction coordinator, cleanup or media download is introduced. Common multipart edits and Image SSE are unsupported before reading input. Upload source/factory ownership stays with the application, and per-call HTTP resources must finish raw byte/length/EOF/disposal/cancellation checks before a snapshot or input confirmation is returned. Native input parameters are not inferred from public size/quality/count conventions.

## Native Jimeng Visual Image

`JimengImageAdapter` implements the existing Image generation contract within `Image.Volcengine`, alongside the separate Ark adapter. It owns a fixed root `CVProcess` POST/version, explicit `RequestKey`, independent AK/SK/optional security token and per-call UTC signature. It references only Image, Infrastructure and standard HTTP support; no Video/LLM package, coordinator or credential binding is reused. The application lends the factory and optional `TimeProvider`; each call owns and disposes its HTTP resources. No new capability abstraction or dependency edge is required.

```mermaid
classDiagram
IImageGenerationAdapter <|.. JimengImageAdapter
JimengImageAdapter --> JimengImageOptions : complete signed target
JimengImageAdapter --> JimengImagePayload : frozen native request bytes
JimengImageAdapter --> JimengImageSigner : fixed Visual signing scope
JimengImageAdapter --> TimeProvider : borrowed UTC clock
JimengImageAdapter --> HttpBodyReader : bounded original bytes and EOF
JimengImageAdapter --> JimengImageJson : native code and independent arrays
ImageGenerationResult --> GeneratedImage : original string item views
```

Public route `Model` is metadata; actual native `req_key` comes only from the complete target. Prompt and root extensions retain exact JSON semantics without default return format/size/switch injection. Root non-10000 codes and native signature/API errors preserve the original bytes/status/content type. `Data` retains all original envelope/algorithm/request IDs/time/status/unknown fields. Base64 and URL arrays retain separate original order, are never paired, and expose original JSON string items through explicit Image views. No fabricated timestamps/images, decoding, downloads, automatic retries, SSE or asynchronous task/polling service is introduced. Native success is published only after full byte/length/read/disposal/cancellation boundaries. Availability remains specific to the explicit service identifier and account; phased-out services are not automatically migrated.

## Native deployment-scoped Azure Image

`Image.Azure` depends only on Image, Infrastructure and standard HTTP factory support. Generation and editing use independent existing Image routes/adapters; there is no dependency on Image.OpenAI, LLM, Audio or an application host. Fixed resource/deployment/version/API Key and optional body model are explicit. The public route never becomes a native model; returned UpstreamModel is the deployment. Literal deployment dots and original version text remain bound to the target.

```mermaid
classDiagram
IImageGenerationAdapter <|.. AzureImageAdapter
IImageEditAdapter <|-- IStreamingImageEditAdapter
IStreamingImageEditAdapter <|.. AzureImageEditAdapter
AzureImageAdapter --> AzureImageOptions : own complete target
AzureImageEditAdapter --> AzureImageOptions : independent complete target
AzureImageAdapter --> AzureImageTarget : fixed URI/auth and bounded HTTP
AzureImageEditAdapter --> AzureImageTarget
AzureImageTarget --> HttpBodyReader : complete bytes and EOF
AzureImageAdapter --> AzureImagePayload : JSON generation
AzureImageEditAdapter --> AzureImagePayload : native multipart, no JSON conversion
AzureImagePayload --> BorrowedStreamContent : current-position single-use images/mask
AzureImageAdapter --> AzureImageJson : original complete result and native errors
AzureImageEditAdapter --> AzureImageJson
AzureImageAdapter --> AzureImageStream : explicit native SSE
AzureImageEditAdapter --> AzureImageStream : multipart SSE
AzureImageStream --> AzureImageSse : per-call native event validation
AzureImageStream --> AzureImageReadStream : raw byte/length boundary
AzureImageSse --> SseReader : framing only
```

Generation JSON is snapshotted/encoded before creating a client. Multipart copies metadata, image/mask lists and literal ordered fields while borrowing original readable streams. A single image uses image; multiple use image[], with an independent mask. Unknown/repeated text fields, empty values, false/zero and native JSON precision remain original; protected field overrides, duplicate known scalars, invalid Unicode/header metadata and reused stream identities fail before I/O. Body model is optional and never inferred. File bytes are neither inspected nor buffered for a total content length; each bounded upload refuses implicit replay and leaves the input open.

Call-owned content/message/response/client must finish reading/disposal before publishing complete JSON. HTTP length, byte bounds, UTF-8, unambiguous JSON, native errors and original image payloads are checked. Native URLs/Base64, filtering objects, usage and unknown fields remain intact without arithmetic, pixel work or downloads. Each operation keeps its own native error exception, including original status/content type/body. The supplier-local target only shares fixed endpoint/authentication and HTTP transport, with no selection, workflow or cross-capability state. Factory/inputs stay application-owned and no automatic retry/failover occurs. Native generation and multipart edit SSE preserve complete original JSON and separate SSE identity, without JSON-to-event fallback. Only explicit stream entry inserts true when omitted; a conflicting false fails before I/O. Native n is validated in the documented 1–10 range without rewriting its original integer spelling or injecting an omitted default. Completion requires original native image completions for that request count; partial counts are not progress promises. Original partial indices do not become fabricated output IDs. Progress before the first completed image streams immediately; the first completion and subsequent event tail are held in original order until EOF, raw byte/length checks and HTTP resource disposal all succeed. IsCompleted on edits marks the whole call only on the last native completed image, preserving earlier per-image completed JSON with false. Optional DONE follows actual native completion, cannot replace it and produces no fake event. Missing/excess/duplicate completion, wrong family/identity, late errors, invalid tails, cancellation and read/disposal failures cannot first publish success. Single-use enumeration and early stop preserve borrowed inputs; no replay/reconnect occurs. The helper is supplier-local Image HTTP/framing, with per-enumeration protocol state and no cross-capability coordinator. Dated editing uses native multipart; JSON image references are rejected without media fetching or inferred conversion. Independent xUnit v3 wire/lifecycle tests use fake HTTP; real Azure/model/quality/filter acceptance remains unverified.

## Native SunoAPI Audio provider

`Audio.SunoAPI` depends only on Audio, Infrastructure and the standard HTTP factory package. It targets the explicitly configured unofficial Suno-API proxy protocol, with no service/model default or account management. `SunoAudioAdapter` supports MUSIC/LYRICS on one fixed target, native batch POST status (including single-ID status queries) and separate raw GET results. Author GET data has no status and cannot establish task completion. Full native records and original envelopes remain cloned, with unknown JSON, song/lyrics/cover fields, exact IDs/numbers and signed addresses retained.

```mermaid
classDiagram
IAudioTaskAdapter <|-- IAudioBatchTaskAdapter
IAudioTaskAdapter <|-- IAudioTaskResultAdapter
IAudioBatchTaskAdapter <|.. SunoAudioAdapter
IAudioTaskResultAdapter <|.. SunoAudioAdapter
SunoAudioAdapter --> SunoAudioOptions : fixed proxy + explicit auth + optional music mv
SunoAudioAdapter --> SunoAudioJson : provider-local identity and lifecycle
SunoAudioAdapter --> HttpBodyReader : bounded complete body
SunoAudioAdapter ..> SunoAudioException : original HTTP/native error
SunoAudioAdapter ..> SunoAudioTaskMissingException : actual omission, no synthetic state
```

The public route is not native mv. MUSIC binds an explicitly configured version, inserting it only when omitted; lyrics-only targets need no dummy music model. Native string success acknowledgements remain Submitted with no fabricated native status. Exact known task statuses determine lifecycle; unknown states and partial media remain nonterminal. Success validates original output and rejects contradictory errors/ID associations. Known legacy nested task carriers are checked without flattening. Batch omissions remain explicit; duplicates/extras/wrong actions fail. Separate GET result echoes are checked but data-only results have no inferred state. Request bytes are fixed before HTTP creation, and all call-owned resources finish reading/disposal before a result is published. Anonymous authentication is explicit and clears inherited Authorization; credential/model/root/adapter/policies remain in the complete target digest. No provider cross-reference, protocol conversion, media fetching/rendering, implicit retry, polling or callback service is introduced. Independent xUnit v3 fake-HTTP vectors verify protocol/ownership; real proxy/model acceptance and music quality remain unverified.

## Independent native Audio tasks

`AudioOptions.TaskRoutes` adds optional task registration alongside independent speech, transcription and translation routes. `AudioTaskClient` owns only Audio task selection/association; no Video/LLM reference or shared business coordinator is introduced. Provider packages implement the Audio contracts and own their HTTP/protocol state. The capability core implements no supplier operation by itself.

```mermaid
classDiagram
AudioClient --> AudioTaskClient : optional Tasks
AudioOptions --> AudioTaskRoute : TaskRoutes
AudioTaskRoute --> IAudioTaskAdapter : complete targets
AudioTaskClient --> AudioTaskRequest : explicit native Operation + JSON
AudioTaskClient --> AudioTaskReference : route + target digest + operation + task ID
IAudioTaskAdapter <|-- IAudioBatchTaskAdapter
IAudioTaskAdapter <|-- IAudioTaskResultAdapter
IAudioTaskAdapter --> AudioTaskSnapshot : original native object + explicit state
IAudioBatchTaskAdapter --> AudioTaskBatchSnapshot : actual returned tasks + native envelope
AudioTaskClient --> AudioTaskBatchResult : requested order + MissingReferences
IAudioTaskResultAdapter --> AudioTaskResult : original result without inferred state
```

Only first submission selects one complete target. References scope a SHA-256 configuration digest to the public route, stable target/credential/model/adapter identity and explicit native operation. Registration snapshots route/target collections; query restores the original target and checks configuration before and after I/O. No filtering, automatic retry, failover, Session/cache or cross-capability state is added. Targets remain application-owned. Restored equivalent configurations can query persisted references; removed/changed targets and different returned IDs/operations fail.

Requests snapshot native JSON before dispatch, preserving exact numbers, nulls, nested fields and Unicode while rejecting duplicate fields, invalid Unicode and public model overrides. Snapshots clone complete original JSON and retain native status/error/media fields; unknown/submitted/running states are nonterminal. Native result validity and lifecycle interpretation belong to providers. Calls verify cancellation and association before exposing results.

Optional native batch support permits mixed operations only on one complete target/public route with distinct task IDs. Results are associated in request order; missing tasks are reported separately, without synthetic windows, while native envelope/order remain unchanged in Data. Extra/duplicate/wrong-operation returns fail, and unsupported batch does not become sequential requests. An optional separate raw-result method returns a cloned native object plus reference without inferred state. Media addresses, partial tracks or lyrics alone cannot imply terminal success. All methods are explicit one-shot operations; no polling, callback server, media download/rendering or billing. Verification uses offline application-owned adapter doubles; no live music acceptance is claimed.

## Native Azure deployment-scoped audio

`Audio.Azure` depends only on Audio, Infrastructure and standard HTTP factory support. `AzureSpeechAdapter` and `AzureAudioFileAdapter` implement existing Audio contracts. Both own their protocol/response flows; a private same-capability `AzureAudioTarget` only validates fixed URI/identity values and builds headers. There is no common LLM/Audio/Video coordinator or cross-provider reference.

```mermaid
classDiagram
INativeSpeechAdapter <|.. AzureSpeechAdapter
IAudioTranscriptionAdapter <|.. AzureAudioFileAdapter
IAudioTranslationAdapter <|.. AzureAudioFileAdapter
AzureSpeechAdapter --> AzureAudioOptions : explicit fixed resource/deployment/version/key
AzureAudioFileAdapter --> AzureAudioOptions : separate configured target
AzureSpeechAdapter --> AzureAudioTarget : URI and header values only
AzureAudioFileAdapter --> AzureAudioTarget
AzureAudioFileAdapter --> BorrowedStreamContent : bounded caller-owned upload
AzureSpeechAdapter --> HttpBodyReader : original bounded error bytes
AzureAudioFileAdapter --> HttpBodyReader : complete native body
```

Public route names never become native path/body model selectors. The resource root, literal deployment and explicit API version identify a call; no default version, dot removal, model lookup or auth discovery occurs. Optional fixed `BodyModel` is omitted unless configured and remains distinct from deployment. File result target metadata records the native deployment selector, not an inferred underlying model. API Key authentication is provider-owned and isolated from LLM Azure identity.

Speech freezes native JSON before I/O, preserving optional/null/unknown values, and produces ordered opaque bytes plus explicitly named SDK HTTP records with original headers. File calls preserve native part order, duplicates, literal values, borrowed input position and full JSON/text/subtitle body. Model/voice/range defaults, estimated LLM usage and language conversion are never invented. Native success requires HTTP200, valid original output and EOF/length/resource/cancellation completion. Final speech records and file results cannot escape late failures. Unsupported SSE/native input mappings fail explicitly. No retry, target switch, poller, file manager, Entra login or generic proxy is introduced.

## Explicit compatible audio configurations

SiliconFlow voice-based binary speech and native multipart transcription reuse existing `Audio.OpenAI` adapters with explicit `BaseAddress`, actual model, credential, and provider identity. There is no new package, dependency edge, native voice-relaxation switch or common capability change. Request/response wire, errors, opaque audio, original JSON/text field types, borrowed uploads and terminal/disposal/cancellation behavior are verified through those public configured targets.

```mermaid
classDiagram
SpeechRoute --> OpenAiSpeechAdapter : explicit compatible speech target
AudioTranscriptionRoute --> OpenAiAudioFileAdapter : explicit compatible recognition target
OpenAiSpeechAdapter --> OpenAiSpeechOptions : root + model + identity
OpenAiAudioFileAdapter --> OpenAiAudioFileOptions : separate root + model + identity
```

Compatibility is operation/profile-specific. A URL, model label or supplier's broad SDK-compatibility statement does not relax native schema requirements or prove other operations. Reference-only/empty-voice TTS, provider-specific SSE, translation and independent voice/file services are not added by these configurations. Public native JSON can retain explicit compatible extra fields without inventing defaults; real model acceptance remains separate from offline wire retention.

## Explicit Cloudflare native audio inputs

`Audio.Cloudflare` references only Audio, Infrastructure and the standard HTTP factory package. `CloudflareAudioFileAdapter` implements existing file recognition/translation interfaces with a fixed API root/account/model/credential and an explicit input format. The public route remains distinct in `AudioResultMetadata`. Raw binary forwards current-position audio unchanged and rejects additional fields and translation; it has no native task carrier. JSON/Base64 sets the matching native transcribe/translate task and preserves literal JSON field values, including nested types and exact numbers. No model-name inference, automatic profile switch or hidden text transformation is involved.

```mermaid
classDiagram
IAudioTranscriptionAdapter <|.. CloudflareAudioFileAdapter
IAudioTranslationAdapter <|.. CloudflareAudioFileAdapter
CloudflareAudioFileAdapter --> CloudflareAudioFileOptions : explicit fixed target and input format
CloudflareAudioFileAdapter --> BorrowedStreamContent : bounded original bytes
CloudflareAudioFileAdapter --> CloudflareAudioJsonContent : supplier Base64 JSON framing
CloudflareAudioJsonContent --> BorrowedStreamContent : bounded single-use source
CloudflareAudioFileAdapter --> HttpBodyReader : bounded original response
CloudflareAudioFileAdapter --> AudioFileResult : complete native bytes and content type
```

Supplier JSON framing streams Base64 with bounded buffers, without full-file prebuffering, stream ownership transfer or retry. Raw metadata fields unsupported by a selected input schema fail rather than disappear. Native REST success/errors and required text structure are validated; empty recognition text remains valid. Whole response bytes retain words/segments/transcription data/VTT/diagnostics and unknown fields. A complete result waits for body/declared-length checks, owned HTTP/content/client disposal and final cancellation. Upload and factory remain borrowed. There is no SSE, Worker deployment, audio chunking service, task polling or cross-capability coordinator. Offline fixtures establish protocol behavior, not live recognition/translation quality.

## Bounded borrowed uploads

Infrastructure additionally exposes `BorrowedStreamContent(Stream, long maximumBytes)`. Its existing constructor remains compatible. A positive bound counts raw bytes from the current position without inspecting length, buffering, rewinding or closing the caller's input. Exceeding it cannot write a block beyond the bound or trigger replay; partial output and one consumed source block can remain. Protocol framing, encoding, field names and native success remain supplier-owned.

```mermaid
classDiagram
BorrowedStreamContent --> Stream : borrows single-use source and destination
BorrowedStreamContent --> UploadByteLimit : explicit transport policy
```

## MiniMax native synchronous speech

`Audio.MiniMax` references only Audio, Infrastructure and the standard HTTP factory package. `MiniMaxSpeechAdapter` implements the existing `INativeSpeechAdapter`; no new common contract or capability dependency is introduced. Fixed server/model/credentials belong to the supplier target. Original request parameters are snapshotted before factory execution; root model is the configured upstream model, while the public model remains a route name. No model catalog, voice remapping or stream-flag rewrite occurs.

```mermaid
classDiagram
INativeSpeechAdapter <|.. MiniMaxSpeechAdapter
MiniMaxSpeechAdapter --> MiniMaxSpeechOptions : fixed native target
MiniMaxSpeechAdapter --> HttpBodyReader : bounded bytes only
MiniMaxSpeechAdapter --> SpeechChunk : complete original JSON
MiniMaxSpeechAdapter --> MiniMaxSpeechException : raw HTTP and business failure
```

The native nonstream endpoint validates business success and completed data status, then decodes hex or retains original URL spelling in native JSON. URL results have empty audio bytes; the application explicitly consumes the URL, with no download of audio/subtitles by the SDK. The public byte-oriented bridge supports hex only and preserves unmapped settings. Complete JSON, original usage, trace IDs and unknown exact-number fields remain supplier-native. Success waits for full HTTP EOF/length checks, outer disposal and cancellation. SSE, WebSocket, asynchronous synthesis, retries and polling are outside this entry. Offline fixtures do not establish live account/model acceptance.

## Explicit Volcengine V1 speech

`Audio.Volcengine` owns `VolcengineV1SpeechAdapter`, explicit HTTP/WebSocket transport options, its injectable socket factory, binary codec and native exception. It implements the existing optional `INativeSpeechAdapter`; no common Audio result, entry dependency or other capability changes. Existing V3 HTTP remains a separate adapter. Only bounded HTTP bytes are shared through the provider's direct Infrastructure dependency.

```mermaid
classDiagram
INativeSpeechAdapter <|.. VolcengineV1SpeechAdapter
VolcengineV1SpeechAdapter --> VolcengineV1SpeechOptions
VolcengineV1SpeechAdapter --> HttpBodyReader : HTTP bytes only
VolcengineV1SpeechAdapter --> IVolcengineV1SpeechWebSocketFactory : borrows factory
IVolcengineV1SpeechWebSocketFactory --> WebSocket : transfers call ownership
VolcengineV1SpeechAdapter --> SpeechChunk : native JSON or named binary record
VolcengineV1SpeechAdapter --> VolcengineV1SpeechException : original failure bytes
```

Calls snapshot original native JSON before I/O, bind configured app/cluster and explicit operation, and preserve the caller's independent body token, UID, request ID, optional model and extensions. The public speech bridge maps only explicit common text/audio fields. No credentials, request IDs, voice choices, usage or model defaults are discovered or invented.

HTTP requires a matching echoed request ID, native success code, negative final sequence and valid bounded audio. Binary transport preserves original wire/header/payload and frontend JSON in explicitly named SDK records, handles both negative-final flags and retains full UInt32 errors. Native final audio and trailing metadata remain buffered until normal peer close, socket disposal and final cancellation. Early close, extra audio, late errors or resource/close failures cannot publish completion. Wire/decoded/frame/fragment bounds are call-local. Factories remain borrowed; no reconnect, persistent session, polling or cross-capability coordinator is added. V1 is an explicit not-recommended native profile; offline fixtures do not establish live model/account acceptance.

## Shared transport infrastructure

`NdjsonReader` is a capability-independent raw LF record framer. Independent returned byte snapshots retain CR, blank records and arbitrary bytes; a nonempty EOF record may lack LF. Explicit positive per-record and total raw-byte limits count CR within a record and all delimiters in the total. Optional Content-Length is validated before reading and at EOF. The reader never inspects source Length/Position, disposes a borrowed stream, parses JSON, infers a supplier terminal or retries. Cancellation is checked through final enumeration. Ollama uses this shared transport while retaining its existing blank-line/strict JSON/done semantics and per-record-only stream policy (`long.MaxValue` total); provider-owned normal EOF and resource closure remain necessary for terminal publication.

`Asgard.Loki.Infrastructure` is an independent packable .NET library with no capability, provider, Abstractions or external package dependency. Its public API provides `SseFrame`, `SseReader.ReadAsync(Stream, CancellationToken, bool strictUtf8)`/`ReadBoundedAsync`, `HttpBodyReader.ReadAsync/CopyToAsync`, `NdjsonReader.ReadAsync`, and `BorrowedStreamContent`. These types describe only complete Server-Sent Events, transport metadata and bounded raw bytes. Providers own HTTP/authentication, byte limits, JSON/protocol parsing, native lifecycle, terminal/error semantics and IO lifetime. The parser leaves its borrowed stream open and returns retry hints without retrying.

```mermaid
classDiagram
class Infrastructure["Asgard.Loki.Infrastructure"]
class SseFrame {
    +string Data
    +string EventName
    +string EventId
    +long RetryMilliseconds
}
class SseReader {
    +ReadAsync(Stream, CancellationToken, bool) IAsyncEnumerable~SseFrame~
    +ReadBoundedAsync(Stream, long, CancellationToken, bool, long?) IAsyncEnumerable~SseFrame~
}
Infrastructure --> SseFrame : publishes
Infrastructure --> SseReader : publishes
class NdjsonReader {
    +ReadAsync(Stream, int, long, CancellationToken, long?) IAsyncEnumerable~ReadOnlyMemory~
}
Infrastructure --> NdjsonReader : publishes
OllamaLlmProvider ..> Infrastructure
OpenAiLlmProvider ..> Infrastructure
VolcengineLlmProvider ..> Infrastructure
AnthropicLlmProvider ..> Infrastructure
GoogleLlmProvider ..> Infrastructure
AzureLlmProvider ..> Infrastructure
GoogleVertexLlmProvider ..> Infrastructure
AwsMantleLlmProvider ..> Infrastructure
OpenAiSpeechAdapter ..> Infrastructure
VolcengineV1SpeechAdapter ..> Infrastructure
MiniMaxSpeechAdapter ..> Infrastructure
CloudflareAudioFileAdapter ..> Infrastructure
AzureSpeechAdapter ..> Infrastructure
AzureAudioFileAdapter ..> Infrastructure
OpenAiImageAdapter ..> Infrastructure
GoogleVideoAdapter ..> Infrastructure
GoogleVertexVideoAdapter ..> Infrastructure
MiniMaxVideoAdapter ..> Infrastructure
KlingVideoAdapter ..> Infrastructure
ViduVideoAdapter ..> Infrastructure
XaiVideoAdapter ..> Infrastructure
MidjourneyVideoAdapter ..> Infrastructure
```

Forty-seven production projects directly reference this package. They compile no copies of transport sources and use no friend-assembly access. Provider-native state stays in its owning package. Google's `NativeLlmHttp` remains a private Google implementation because it carries `LlmUpstreamException` and is used only there. There is no shared LLM/Audio/Video business coordinator. The entry still references only Abstractions, which remains limited to module contracts; capabilities never reference one another.

Solution folders separate Foundation, Infrastructure, Capabilities and Conversion, with provider packages and corresponding tests grouped by vendor (GoogleVertex nested under Google). Display grouping preserves physical project paths, package IDs and namespaces. Infrastructure precedes dependent supplier packages in the pack/metadata/publication inventory; package checks verify its empty dependency set and all explicit incoming references.

`HttpBodyReader.ReadAsync` is an independent .NET-only byte transport primitive. It borrows `HttpContent`, consumes and disposes its stream, validates explicit raw-byte limits and Content-Length agreement, then checks final cancellation. Arbitrary binary bytes remain unchanged. HTTP status/media type, outer request/response/client ownership, JSON and native result/error/lifecycle interpretation remain provider responsibilities. Providers report success only after outer disposal and final cancellation checks. There is no retry, scheduling or shared business state.

```mermaid
classDiagram
VolcengineVideoHttp --> HttpBodyReader : bounded bytes only
HttpBodyReader --> HttpContent : borrows content
HttpBodyReader --> Stream : reads and disposes
```

`HttpBodyReader.CopyToAsync` shares the bounded EOF/length/cancellation path with buffered reading while writing into a borrowed destination. `BorrowedStreamContent` performs single-use upload from a borrowed input without length/position inspection, rewind, buffering or close. Input/destination streams remain caller-owned according to those explicit contracts; partial destination writes can remain on failure. These .NET-only primitives carry no capability fields, credential discovery, model state or retries. Audio.OpenAI and Image.OpenAI share the same upload content implementation through their existing Infrastructure references.

```mermaid
classDiagram
OpenAiAudioFilePayload --> BorrowedStreamContent
OpenAiImageEditPayload --> BorrowedStreamContent
BorrowedStreamContent --> Stream : borrows input
HttpBodyReader --> Stream : borrows copy destination
```

## Independent Video task contracts

`AddVideo(VideoOptions)` and `.Video` use the same module mechanism as the other independent capabilities. The entry package still references only Abstractions. Video references only Abstractions; it does not reuse LLM Session/cache state, Audio flow or Image task coordination. `VideoTaskRequest` holds the public route and original supplier JSON parameters; a supplier adapter owns its actual server/model/credential/native operation. Submit snapshots input before waits and selects one complete target once. No generation retry/failover occurs.

```mermaid
classDiagram
ILokiClientBuilder ..> VideoExtensions : AddVideo
VideoExtensions --> VideoConfiguration : validates all targets
VideoConfiguration --> VideoTarget : captures full identity
VideoClient --> VideoRouteState : per-client initial selection
VideoRouteState --> VideoTarget : fixed target lookup for query
VideoTarget --> IVideoTaskAdapter : borrows
VideoClient --> VideoTask : returns
VideoTask --> VideoTaskReference : persistent routing identity
VideoTask --> VideoTaskSnapshot : original native result
IVideoTaskAdapter --> VideoTaskSnapshot : submit or explicit get
```

`VideoTaskReference` contains public model, target ID, fingerprint and original task ID, never raw credentials. Its fingerprint uses JSON component boundaries and covers the public route plus the adapter's complete stable identity. Each adapter must include server, actual model, credential identity, implementation/operation and resource policy in that identity. The reference is an application-owned routing/consistency record, not an authorization token. Reconstructing a client can use the persisted reference only against the same configured target; changed route/server/model/credential/implementation or a removed target fails before IO. Mutable custom-adapter identity is checked again before/after native calls. Returning another task's ID is a protocol error.

`GetAsync(reference)` performs exactly one caller-requested native query and returns current status, original error, output metadata/URLs and unknown fields in `VideoTaskSnapshot.Data`. Suppliers map only known lifecycle values to `VideoTaskState`; original status stays separate. HTTP success, accepted submission and unknown states do not imply generation success. There is no implicit state cache, hosted polling, retry, automatic content transfer, URL refresh, asset synchronization or format conversion. Adapters/factories remain borrowed; suppliers own per-call IO resources. Video currently owns native JSON task submission/query contracts. Supplier-specific media transports are added only when an in-scope native operation requires them.

### Native Ark video tasks

`Asgard.Loki.Video.Volcengine` references Video, Infrastructure and `Microsoft.Extensions.Http`; it has no other capability dependency. `VolcengineVideoAdapter` implements one native task submission or explicit query. `VideoTaskRequest.Snapshot()` validates and copies the public route and complete original parameters before waits, shared by the core and direct adapter entry. The configured actual model replaces only the reserved root model field. Native media/assets, tools, callback settings and unknown fields retain their structure.

```mermaid
classDiagram
IVideoTaskAdapter <|.. VolcengineVideoAdapter
VolcengineVideoAdapter --> VolcengineVideoOptions : captures complete target
VolcengineVideoAdapter --> VolcengineVideoHttp : private bounded JSON transport
VolcengineVideoAdapter --> VideoTaskRequest : snapshots before IO
VolcengineVideoAdapter --> VideoTaskSnapshot : native status and complete data
VolcengineVideoAdapter --> VideoUpstreamException : original HTTP/API error
```

The adapter identity covers actual model, normalized root, credential digest, client name, implementation and byte policies. Queries through a persisted reference retain that binding, while the server's resolved model/version remains raw result data. HTTP 200 task failures remain snapshots with native errors. HTTP/API failures throw `VideoUpstreamException`, preserving status, content type and copied original body bytes. Known success requires its native video URL; unknown states remain nonterminal.

The private JSON-only transport delegates bounded byte reading to Infrastructure while retaining all native JSON/error/task interpretation. A result is returned only after full bounded body validation, declared-length agreement, resource disposal and final cancellation checks. The factory is borrowed; created clients and per-call messages/streams are disposed. Neither path retries, polls, downloads media, hosts callbacks nor refreshes URLs. See the [provider API and limits](../src/Asgard.Loki.Video.Volcengine/README.md).

### Optional native Video HTTP response window

`VideoTaskSnapshot` retains its original four-argument JSON-object constructor. An additive optional `VideoTaskHttpResponse` captures a copied status/body/content-type window; the Video capability still references only Abstractions and owns no HTTP client or transport coordinator. A provider may represent a genuinely zero-byte HTTP 202 query as running with no native status and no JSON: `HasJsonData=false`, `Data` is Undefined, and JSON serialization omits Data. Every other absent/non-object JSON combination is rejected. JSON-bearing calls keep their original data, with optional raw HTTP metadata kept separately. Both JSON-only and empty-response snapshots round-trip without synthesizing native fields. TaskId remains SDK call context when the native query does not echo it.

```mermaid
classDiagram
VideoTaskSnapshot --> VideoTaskHttpResponse : optional immutable raw window
VideoTaskSnapshot --> JsonElement : native object or explicit absence
IVideoTaskAdapter --> VideoTaskSnapshot : supplier owns protocol and status
```

The response window copies input and output byte arrays and carries no authentication headers. Suppliers still own bounds, reading, disposal, final cancellation and native terminal validation. No new dependency, provider operation, poller, retry or capability-to-capability reference is introduced.

### Ark inference media assets

`VolcengineAssetClient` is a supplier-owned native API in Video.Volcengine. It exposes ten explicit Create/Get/List/Update/Delete Asset/AssetGroup methods accepting original JSON, returning a complete owned `VolcengineAssetResult`. It adds no universal asset contract or capability dependency. The module entry and `IVideoTaskAdapter` remain unchanged. Assets are media inputs for native video generation via `asset://` references; they do not introduce general file storage or VOD functionality.

```mermaid
classDiagram
VolcengineAssetClient --> VolcengineAssetOptions : captures independent AK/SK configuration
VolcengineAssetClient --> VolcengineRequestSigner : signs actual JSON bytes
VolcengineAssetClient --> ArkAssetJson : snapshots native parameters
VolcengineAssetClient --> VolcengineVideoHttp : shared private bounded IO
VolcengineAssetClient --> VolcengineAssetResult : complete native envelope
VolcengineAssetClient --> TimeProvider : borrows signing clock
VolcengineAssetResult --> JsonElement : owns immutable data
```

The native root is `ark.cn-beijing.volcengineapi.com`, distinct from the video inference root. Each explicit method fixes Action and Version; the signer fixes service `ark` and signs the exact POST body hash, root path, canonical query, host, content type, date and optional security token using independently configured AK/SK and region. No credential discovery, refresh, borrowing from another capability or secret serialization occurs. Factory/clock are borrowed; transport resources are per-call owned. Signing intermediates are cleared after use.

Unknown native fields, opaque pagination tokens, project/group/type IDs and preprocessing status/errors stay intact. List calls return one page, and callers preserve their original filters/project/sort while selecting either token or page-number mode. Response operation/version/service/region and returned resource identity are checked. HTTP/API errors retain original bytes via `VideoUpstreamException`; `Result.Status=Failed` is a native asset result, not a successful preprocessing claim. Only upstream `Active` means ready. The SDK supplies no pagination loop, preprocessing poller, asset synchronization, cleanup policy, local storage, media fetch or callback host. Group deletion is an explicit native call; the upstream defines its cascading effect and authorization.

### Native DashScope video tasks

`Asgard.Loki.Video.Ali` references Video, Infrastructure and `Microsoft.Extensions.Http`. `AliVideoAdapter` implements native video task submission and one explicit task query. `AliVideoOptions.Operation` chooses video-generation or image2video before IO; no model-name heuristic, parameter conversion or capability-to-capability call is involved. The configured root includes the selected region/workspace API path. Request snapshots preserve the native input/parameters containers, unknown fields and numeric precision; only reserved root model comes from the configured target.

```mermaid
classDiagram
IVideoTaskAdapter <|.. AliVideoAdapter
AliVideoAdapter --> AliVideoOptions : captures complete target
AliVideoOptions --> AliVideoOperation : explicit native service
AliVideoAdapter --> AliVideoHttp : provider-owned native parsing
AliVideoHttp --> HttpBodyReader : shared bounded bytes
AliVideoAdapter --> VideoTaskSnapshot : complete native envelope
AliVideoAdapter --> VideoUpstreamException : original HTTP/API error
```

The target identity includes normalized server, actual model, credential digest, selected operation, client name, implementation and byte policies. Persisted references cannot move between native services even though both use the same task-query endpoint. POST sets native Bearer and async headers; GET escapes the original task ID as a single path segment and performs one call. Factories are borrowed; created clients/messages and response streams are disposed before final cancellation and result delivery. The SDK adds no retry, failover, polling, callback host or media download.

The adapter retains the complete `request_id/output/usage` envelope and original nested task errors. Known lifecycle states map to Video values, while native `UNKNOWN` and future states remain unknown/nonterminal without an invented expiry/failure conclusion. Known success requires an original nonempty video result URL; missing/foreign task IDs or status are protocol errors. HTTP and root API errors preserve raw bytes in `VideoUpstreamException`; a failed native task remains a result. See the [provider API and limits](../src/Asgard.Loki.Video.Ali/README.md).

## Native Jimeng Visual video

`JimengVideoAdapter` stays in Video.Volcengine and implements the existing task contract. The target explicitly captures Visual root, actual `req_key`, independent AK/SK/token identity, native `cv` service/`cn-north-1` region/`2022-08-31` version, client and limits. There is no new package, capability dependency, model alias conversion or media-based request-key selection. Ark assets and Visual share only provider-private root-POST signing plus strict JSON/HTTP utilities; their business/native result semantics remain separate.

```mermaid
classDiagram
IVideoTaskAdapter <|.. JimengVideoAdapter
JimengVideoAdapter --> JimengVideoOptions : immutable complete target
JimengVideoAdapter --> VolcengineRequestSigner : explicit cv service
VolcengineAssetClient --> VolcengineRequestSigner : explicit ark service
JimengVideoAdapter --> VolcengineVideoHttp : strict JSON and lifetime
VolcengineVideoHttp --> HttpBodyReader : shared bounded bytes
JimengVideoAdapter --> VideoTaskSnapshot : original native envelope
```

Submit and query are fixed signed POST Actions over the original serialized bytes. Submit reserves `req_key` for the target. Query preserves original task ID, request key and optional native `req_json` string/unknown fields through a supplier-owned overload; extras cannot override identity fields. Inputs snapshot before waits. Persisted common Video references continue to enforce complete-target binding, while direct native calls use the explicitly selected adapter.

The adapter checks outer integer `code` before `data.status`. Native errors preserve raw envelopes in `VideoUpstreamException`, including processing errors; HTTP 200 or `done` alone never proves success. Known successful results require the original video URL. Explicit expiry is terminal, while ambiguous `not_found` and future statuses stay unknown/nonterminal. Query responses often omit task ID: the SDK snapshot uses the original request ID only as correlation context and never inserts it into native Data. Optional native echoes must match when present. Redundant root status, unknown fields and metadata remain unchanged. See the [provider contract and upstream availability note](../src/Asgard.Loki.Video.Volcengine/README.md#native-jimeng-visual-video).

## Native Gemini Developer API video

`Asgard.Loki.Video.Google` references Video, Infrastructure and Microsoft.Extensions.Http. `GoogleVideoAdapter` implements the existing JSON task contract with native `models/{model}:predictLongRunning` submission and one explicit operation-name GET. It captures versioned HTTPS root, actual model, key identity, client and resource policies. No Vertex/LLM dependency or shared business coordinator is introduced. Gemini Veo preview availability and the announced 2026-10-22 shutdown are documented in the [provider README](../src/Asgard.Loki.Video.Google/README.md).

```mermaid
classDiagram
IVideoTaskAdapter <|.. GoogleVideoAdapter
GoogleVideoAdapter --> GoogleVideoOptions : captures full target
GoogleVideoAdapter --> GoogleVideoOperation : native LRO parser
GoogleVideoAdapter --> GoogleVideoContent : explicit URI copy only
GoogleVideoAdapter --> GoogleVideoHttp : bounded JSON exchange
GoogleVideoHttp --> HttpBodyReader : shared raw bytes
GoogleVideoContent --> HttpBodyReader : borrowed destination copy
GoogleVideoOperation --> VideoTaskSnapshot : full native envelope
```

The model lives in the URL; native `instances/parameters` and unknown members remain unconverted. The original operation name must match the configured model and requested operation; persisted Video references retain full-target binding. Missing `done` means running. Completed native errors or an explicitly all-filtered result map to failure; valid `generatedSamples` map to success, including partial filtering. Original errors, metadata, all samples and filtering remain in the full JSON. Contradictory or incomplete terminal shapes fail explicitly rather than inventing success.

`CopyContentToAsync(Uri, Stream)` is supplier-owned and caller-driven, without changing the Video capability contract. It authenticates only the configured root's native file-download URI, then follows bounded explicit HTTPS content redirects without forwarding the key. It does not prove file-to-operation ownership or expose file CRUD. The borrowed named HTTP client must disable automatic redirects/retries and default credential headers. Infrastructure supplies byte transfer only; URI/auth/status/media policy stays here. HTTP 200 binary video/octet-stream is copied into the borrowed destination, which can contain partial bytes after failure. Resources finish disposal before final cancellation and successful return. There is no polling, URL refresh, retry or background transfer.

## Native Vertex Veo video

`Asgard.Loki.Video.GoogleVertex` is independent of LLM.GoogleVertex and Video.Google, referencing only Video, Infrastructure and Microsoft.Extensions.Http. It uses explicit HTTPS versioned roots and full `projects/{project}/locations/{location}/publishers/google/models/{model}` resources. Submit calls `predictLongRunning`; each explicit query POSTs the original operation name to `fetchPredictOperation`. No host/project/model discovery, converted gateway ID or background poller is involved.

```mermaid
classDiagram
IVideoTaskAdapter <|.. GoogleVertexVideoAdapter
GoogleVertexVideoAdapter --> GoogleVertexVideoOptions : captures full resource and principal
GoogleVertexVideoAdapter --> VertexVideoHttp : one native HTTP operation
VertexVideoHttp --> IGoogleVertexVideoTokenSource : borrows
IGoogleVertexVideoTokenSource --> GoogleVertexVideoAccessToken : one asserted principal/token/expiry
VertexVideoHttp --> TimeProvider : borrows expiry clock
VertexVideoHttp --> HttpBodyReader : bounded raw bytes
GoogleVertexVideoAdapter --> VertexVideoOperation : native parser
VertexVideoOperation --> VideoTaskSnapshot : full videos/errors/filtering
```

The target fingerprint includes root, actual full resource, stable principal, authentication-source identity, explicit native request project header, HTTP client, implementation and byte policies. Short-lived Bearer rotation retains that binding. Wrong/expired tokens and authentication-source drift fail without changing identities or retrying generation. The application owns login, scopes, refresh and the accuracy of the source's principal assertion; no credentials are discovered or JWTs interpreted. Expiry is rechecked immediately before send, including after factory creation. The source, factory and clock are borrowed, while all call-created resources finish disposal before source/final cancellation checks and result delivery.

Original `instances/parameters` are snapshotted before authentication waits. Full operation names must match project, location, Google publisher, model and requested operation. Missing `done` means running; known terminals distinguish native errors, all-filtered failure and valid native output carriers. Multiple `response.videos`, GCS URIs, inline base64 strings, metadata and unknown fields remain unchanged; no Gemini API result wrapper, data URL, storage client or downloader is introduced. Malformed or contradictory terminals fail explicitly. See the [provider matrix, initialization and limits](../src/Asgard.Loki.Video.GoogleVertex/README.md).

### Native Gemini Omni video

`GoogleVertexOmniVideoAdapter` uses the same Video task contract and borrowed authentication, with a distinct Interactions endpoint, request and result parser. It sends one POST with explicit `background=true` and one GET per requested query, preserving native input order, media references, result steps and error diagnostics. Persisted task references bind the complete endpoint, model, principal and implementation. The adapter checks returned identity and requires a native video carrier before marking a completed interaction as successful.

```mermaid
classDiagram
IVideoTaskAdapter <|.. GoogleVertexOmniVideoAdapter
GoogleVertexOmniVideoAdapter --> GoogleVertexOmniVideoOptions : fixed endpoint model and principal
GoogleVertexOmniVideoAdapter --> VertexVideoHttp : POST submit or GET query
GoogleVertexVideoAdapter --> VertexVideoHttp : Veo transport
GoogleVertexOmniVideoAdapter --> VertexOmniVideoInteraction : native identity state and output
VertexOmniVideoInteraction --> VideoTaskSnapshot : original interaction
```

## Native unofficial Midjourney proxy video

`Asgard.Loki.Video.Midjourney` references Video, Infrastructure and Microsoft.Extensions.Http. It is an HTTP client for an explicitly supplied unofficial proxy root, with no service host, Discord connection or account pool. `MidjourneyVideoAdapter` uses the existing Video submit/query/reference contract; its complete immutable identity captures HTTP/HTTPS root and prefix, actual native VideoType, anonymous or mj-api-secret identity, operation/implementation, client and limits. No Image or other capability reference is introduced.

```mermaid
classDiagram
IVideoTaskAdapter <|.. MidjourneyVideoAdapter
MidjourneyVideoAdapter --> MidjourneyVideoOptions : explicit proxy root and video type
MidjourneyVideoAdapter --> MidjourneyVideoJson : strict original JSON and task ID
MidjourneyVideoAdapter --> MidjourneyVideoProtocol : video states and output carriers
MidjourneyVideoAdapter --> HttpBodyReader : bounded shared bytes
MidjourneyVideoAdapter --> VideoTaskSnapshot : complete original envelope
VideoTaskSnapshot --> VideoTaskHttpResponse : original HTTP window
```

Generation and extension share native submit/video; original parent taskId/index, prompt/media/settings and unknown JSON remain untouched, including index zero. Only configured videoType is injected; case-insensitive aliases cannot override it. Query uses the original escaped task ID and rejects another ID or an explicit non-VIDEO action. Native submission codes1/21/22 retain their meanings and original envelopes; existing-task status is read without rewriting its code or automatically querying. Other codes remain raw API failures even with a result ID.

Known native task states map independently of progress/HTTP success, while modal/future states remain unknown. Complete success validates all video URLs; native legacy imageUrl is accepted only in established VIDEO context, without format guessing or synthetic fields. Original video lists/order/thumbnails, errors, buttons, times and metadata remain Data. Bounded EOF/declared length, outer disposal and final cancellation precede delivery, with a borrowed factory. There is no parent lookup, media fetch, retry, poller, callback receiver, image business coordinator or account/storage/billing service. See the [provider support matrix, initialization and offline-only status](../src/Asgard.Loki.Video.Midjourney/README.md).

## Native xAI video

`Asgard.Loki.Video.XAI` references Video, Infrastructure and Microsoft.Extensions.Http. It implements existing task submit/query contracts with explicit Generate, Edit and Extend operations. Fixed actual model, root, operation, API Key digest, client, implementation and limits enter the complete target identity. Native original generation media, references, voices and first/key/last frames remain JSON; the provider supplies only the configured root model and adds no catalog, setting defaults, conversion or media heuristic.

```mermaid
classDiagram
IVideoTaskAdapter <|.. XaiVideoAdapter
XaiVideoAdapter --> XaiVideoOptions : immutable complete target
XaiVideoOptions --> XaiVideoOperation : Generate Edit Extend
XaiVideoAdapter --> XaiVideoJson : native status and correlation
XaiVideoAdapter --> HttpBodyReader : bounded shared bytes
XaiVideoAdapter --> VideoTaskSnapshot : original JSON or explicit absence
VideoTaskSnapshot --> VideoTaskHttpResponse : original status body type
```

Submission requires original request_id; native queries may omit it, so TaskId retains the requested ID as SDK context without inserting a JSON field. An explicit echo must match. Every result keeps raw HTTP independently of native JSON. Only an exactly empty HTTP 202 query may be running with no JSON/native status; JSON-bearing queries require a native status, and terminal statuses contradict HTTP 202. Known done requires an original video object and URL unless a false respect_moderation marks it filtered; filtered done is terminal Failed while native status/data remain unchanged. Failed requests stay Failed even with positive native cost metadata. Expired remains Expired and future states remain unknown; no charge-based success or synthesized error/usage is introduced.

HTTP/synchronous native errors retain original bytes, while failed-task errors remain task data. Full original fields, actual returned model, usage and URLs remain intact. Complete body/declared length, disposal and final cancellation precede delivery; the factory is borrowed. There is no output download/header forwarding, retry, poller, callback host or storage/account/billing capability. See the [provider support matrix, initialization, limits and offline validation status](../src/Asgard.Loki.Video.XAI/README.md).

## Native Vidu video

`Asgard.Loki.Video.Vidu` references Video, Infrastructure and Microsoft.Extensions.Http. It implements the existing task contract with an explicit text, image, start/end or reference generation operation. Original native JSON is snapshotted and only the fixed actual model is supplied; image counts, metadata actions and model names never change the configured route or inject generation defaults. Native Token authentication and the operation remain supplier-owned.

```mermaid
classDiagram
IVideoTaskAdapter <|.. ViduVideoAdapter
ViduVideoAdapter --> ViduVideoOptions : immutable complete target
ViduVideoOptions --> ViduVideoOperation : four explicit native routes
ViduVideoAdapter --> ViduVideoJson : native task and creation semantics
ViduVideoAdapter --> HttpBodyReader : shared bounded bytes
ViduVideoAdapter --> VideoTaskSnapshot : complete original envelope
```

The persistent target identity includes root, actual model, operation, credential digest, client, implementation and limits; operation drift is rejected even though all four operations share a creations-query route. Native submission `task_id` and query `id` remain distinct and are not filled in for each other. A query must return the original task ID. Known state mapping is explicit, future states remain unknown, and known success requires all original creation identities/URLs with no contradictory native error. Full envelopes preserve ordered media/subjects, all creation links/covers/watermarks, native credits, raw passthrough strings and unknown fields without LLM accounting or format conversion.

HTTP/nonzero numeric API errors retain raw bytes/status/content type; malformed original encoding, correlation and result carriers fail explicitly. Per-call resources finish reading/disposal and final cancellation before a result is delivered; the HTTP factory remains borrowed. There is no media fetch/rewrite, retry, poller, callback receiver, task-management host, billing or general file service. No new universal Video contract, capability dependency or external authentication library is added. See the [provider support matrix, initialization and offline-only validation](../src/Asgard.Loki.Video.Vidu/README.md).

## Native Kling video

`Asgard.Loki.Video.Kling` references Video, Infrastructure and Microsoft.Extensions.Http. Its task adapter binds the selected operation, HTTPS root, actual model, credential digest, client, implementation and byte limits into each task reference.

```mermaid
classDiagram
IVideoTaskAdapter <|.. KlingVideoAdapter
KlingVideoAdapter --> KlingVideoOptions : immutable complete target
KlingVideoOptions --> KlingVideoOperation : explicit native route
KlingVideoOptions --> KlingVideoAuthentication : API Key or AK/SK JWT
KlingVideoAdapter --> KlingVideoJwt : provider-owned HS256 signing
KlingVideoAdapter --> KlingVideoJson : native envelope and task correlation
KlingVideoAdapter --> KlingTaskResult : decode and correlate task snapshots
KlingVideoAdapter --> HttpBodyReader : bounded transport bytes
KlingVideoAdapter --> VideoTaskSnapshot : complete original JSON
```

The adapter snapshots the request before sending. Legacy text2video/image2video operations write the configured `model_name` into the body and query the task ID as a path segment. They accept an API Key or a per-request HS256 JWT from an AK/SK pair. Model-path operations use an API Key, put the configured model in `text-to-video/{model}`, `image-to-video/{model}` or `omni-video/{model}`, and retain the caller's native JSON. They query `tasks?task_ids={id}` and verify the single returned task ID.

Successful legacy tasks expose `task_result.videos`. A successful model-path query exposes the original `outputs` array, including any attached images and at least one video URL. Both retain the native envelope, unknown status values and error bytes. Queries run once per call. See the [provider support matrix and initialization](../src/Asgard.Loki.Video.Kling/README.md).

## Native MiniMax video v1/v2

`Asgard.Loki.Video.MiniMax` references Video, Infrastructure and Microsoft.Extensions.Http. `MiniMaxVideoAdapter` captures an explicit native v1/v2 contract independently of the model name. V1 uses flat generation JSON, a task-ID query parameter and the original file ID. V2 uses native multimodal `content` and a task-ID path segment. Its query returns a `task` envelope by default, or the task object at the root when the submitter requests `response_format: "flat"`. Both formats retain the task ID, status, content and usage.

```mermaid
classDiagram
IVideoTaskAdapter <|.. MiniMaxVideoAdapter
MiniMaxVideoAdapter --> MiniMaxVideoOptions : captures complete target
MiniMaxVideoOptions --> MiniMaxVideoApiVersion : explicit native contract
MiniMaxVideoAdapter --> MiniMaxVideoProtocol : task/file/error semantics
MiniMaxVideoAdapter --> MiniMaxVideoHttp : one raw HTTP exchange
MiniMaxVideoHttp --> HttpBodyReader : shared bounded bytes
MiniMaxVideoAdapter --> VideoTaskSnapshot : complete original result
MiniMaxVideoAdapter --> MiniMaxVideoResultFile : explicit v1 video metadata only
```

The fingerprint binds unversioned root, actual model, credential digest, native version, client, implementation and byte policies. Persisted references cannot move between versions or complete targets. Input snapshots preserve media, settings and unknown fields before waits; no prompt/format conversion, model-based endpoint selection or injected generation defaults occur. Submissions indicate acceptance only. Queries map known native statuses, preserve future values as unknown/nonterminal and require the matching version's output carrier on known success. Task ID mismatches, malformed native envelopes or incomplete results fail explicitly. Root API/HTTP errors retain raw bytes separately from native failed-task data.

The supplier-only `GetResultFileAsync(VideoTaskSnapshot)` revalidates a successful v1 native task and performs one original result-metadata retrieval. It requires matching precise positive int64 file ID and video-generation purpose, retaining full native file metadata and signed URL. It has no arbitrary-file ID entry point or general file-management API. A snapshot remains caller-owned consistency data, not an authorization token; applications call the original bound adapter and the upstream enforces account access. v2 returns its original task content URL without implicit v1 file retrieval. No CDN download/key forwarding, callback host, polling, retry or URL refresh is added. Each exchange finishes body reading, outer resource disposal and final cancellation before result delivery. See the [provider support matrix and initialization](../src/Asgard.Loki.Video.MiniMax/README.md).

## Native OpenAI Realtime

Realtime adds independent `LlmProtocol.Realtime` (256), `IRealtimeClient`, `IRealtimeAdapter`, `IRealtimeConnection` and `RealtimeEvent` contracts to LLM. Registration requires the actual adapter interface, including for alternative targets. `LlmClient.Realtime.OpenAsync` resolves one complete upstream target and wraps the native connection with its original Session binding. Reads/writes validate this binding; expiration or configuration changes cannot silently recreate or move it. Realtime IDs are not HTTP Responses continuation ownership. Entry/abstraction dependencies and all six capability boundaries stay unchanged.

```mermaid
classDiagram
LlmClient --> IRealtimeClient : Realtime
IRealtimeClient <|.. RealtimeClient
RealtimeClient --> LlmInvocation : complete target binding
RealtimeClient --> BoundRealtimeConnection : validates original Session
IRealtimeConnection <|.. BoundRealtimeConnection
BoundRealtimeConnection --> IRealtimeConnection : owns native connection
IRealtimeAdapter <|.. OpenAiLlmProvider
OpenAiLlmProvider --> IOpenAiRealtimeWebSocketFactory : borrows handshake
OpenAiLlmProvider --> OpenAiRealtimeOptions : snapshots byte limit
IRealtimeConnection <|.. OpenAiRealtimeConnection
OpenAiRealtimeConnection --> RealtimeEvent : original JSON
OpenAiRealtimeConnection --> ResponsesWebSocketTransport : private JSON framing only
```

The provider appends `/realtime?model={escaped configured actual model}` to the HTTP(S) root, maps it to WS(S), and adds an isolated Bearer header. There is no default model. Existing constructors/default HTTP/Responses binding bytes are retained; explicit Realtime limits/custom factory identity enter provider identity. Factories are borrowed; each returned open socket is owned once. The combined constructor keeps HTTP, Responses WebSocket and Realtime policies independent. Only private JSON framing/IO resource control is shared; Responses lanes, pending requests and terminal state are not reused.

Input snapshots precede awaits, writes serialize and one active reader is allowed. Known model-selection positions cannot switch the bound model; tool/business data is preserved. Original snapshots retain event IDs, item/call associations, audio, usage, unknown extensions and native errors/statuses. This low-level connection does not aggregate responses, execute tools, manage playback or synthesize success. `response.done` and `error` do not end the connection; normal close ends enumeration without proving response success. Invalid envelopes, binary/oversized/invalid UTF-8 frames, abnormal close and IO/cancellation faults fail explicitly. The application inspects expected native terminals and drives commands/closure; no hidden receive/reconnect/replay loop runs. Logical Session reuse selects the same full target for a new socket, without restoring remote state.

Independent complete duplex fixtures precede production code and public SDK offline tests. This does not establish live OpenAI model/audio acceptance. GPT-Live, WebRTC, SIP, ephemeral session provisioning, Realtime conversion and Audio workflows are outside this operation. See the [provider matrix](../src/Asgard.Loki.LLM.OpenAI/README.md#native-realtime-websocket).

This document is the authoritative contract for package boundaries, public API structure and provider extensions. Update it whenever a dependency or public contract changes. Use UML to describe structural changes.

Approved product scope: LLM, Audio, Video, Image, Embedding and Rerank. The existing UML reflects these six independent capability families; Embedding and Rerank remain separate from LLM. Fine-tuning, independent provider file management, gateway administration and billing are excluded. Audio/image uploads remain inputs to their own model calls. This scope clarification changes no public contract or dependency.

## 1. Package boundaries

Asgard.Loki is a pure .NET library. The entry point is `LokiClient`; it is not a web application. All namespaces begin with `Asgard`.

```mermaid
classDiagram
direction BT
class Abstractions["Asgard.Loki.Abstractions"]
class Client["Asgard.Loki"]
class LLM["Asgard.Loki.LLM"]
class Audio["Asgard.Loki.Audio"]
class Image["Asgard.Loki.Image"]
class Embedding["Asgard.Loki.Embedding"]
class Rerank["Asgard.Loki.Rerank"]
class OpenAIEmbedding["Asgard.Loki.Embedding.OpenAI"]
class GoogleEmbedding["Asgard.Loki.Embedding.Google"]
class OllamaEmbedding["Asgard.Loki.Embedding.Ollama"]
class JinaEmbedding["Asgard.Loki.Embedding.Jina"]
class CohereRerank["Asgard.Loki.Rerank.Cohere"]
class JinaRerank["Asgard.Loki.Rerank.Jina"]
class AliRerank["Asgard.Loki.Rerank.Ali"]
class SiliconFlowRerank["Asgard.Loki.Rerank.SiliconFlow"]
class Video["Asgard.Loki.Video"]
class Ark["Asgard.Loki.LLM.Volcengine"]
class OpenAILLM["Asgard.Loki.LLM.OpenAI"]
class AnthropicLLM["Asgard.Loki.LLM.Anthropic"]
class GoogleLLM["Asgard.Loki.LLM.Google"]
class OllamaLLM["Asgard.Loki.LLM.Ollama"]
class AzureLLM["Asgard.Loki.LLM.Azure"]
class VertexLLM["Asgard.Loki.LLM.GoogleVertex"]
class Conversion["Asgard.Loki.LLM.Conversion"]
class Speech["Asgard.Loki.Audio.Volcengine"]
class OpenAISpeech["Asgard.Loki.Audio.OpenAI"]
class OpenAIImage["Asgard.Loki.Image.OpenAI"]
Client ..> Abstractions
LLM ..> Abstractions
Audio ..> Abstractions
Image ..> Abstractions
Embedding ..> Abstractions
Rerank ..> Abstractions
OpenAIEmbedding ..> Embedding
GoogleEmbedding ..> Embedding
OllamaEmbedding ..> Embedding
JinaEmbedding ..> Embedding
CohereRerank ..> Rerank
JinaRerank ..> Rerank
AliRerank ..> Rerank
SiliconFlowRerank ..> Rerank
Video ..> Abstractions
Ark ..> LLM
OpenAILLM ..> LLM
AnthropicLLM ..> LLM
GoogleLLM ..> LLM
OllamaLLM ..> LLM
AzureLLM ..> LLM
VertexLLM ..> LLM
Conversion ..> LLM
Speech ..> Audio
OpenAISpeech ..> Audio
OpenAIImage ..> Image
```

- Abstractions contains only generic module/client contracts, never capability-specific requests or results.
- The entry implementation references only abstractions. It cannot declare capability-specific initialization methods.
- Each capability owns its public API, protocol models, adapters, routing and state. Capabilities never reference one another.
- Provider naming is `Asgard.Loki.{Capability}.{Vendor}`. Use `Volcengine` for the vendor; Ark is its LLM product.
- Providers depend on their own capability, optional capability-independent Infrastructure and necessary standard dependencies. No umbrella vendor package may force all capabilities to install together.
- Generic shared transport implementation is compiled once in Infrastructure through a minimal public API. Suppliers reference the package directly; linked duplicate production sources and cross-capability business coordinators are prohibited. Supplier-specific helpers remain private in their owning packages.

## Azure native provider

`Asgard.Loki.LLM.Azure` implements the existing Chat/Responses JSON/SSE, optional native Responses compaction and independent Realtime adapter contracts and references LLM, Infrastructure and standard HTTP. It adds no protocol flag, public universal message format or dependency on OpenAI/Conversion/another capability. Native SSE is provider-owned; it does not change the core protocol contracts. See the [provider support matrix](../src/Asgard.Loki.LLM.Azure/README.md).

```mermaid
classDiagram
IChatCompletionsAdapter <|.. AzureLlmProvider
IResponsesAdapter <|.. AzureLlmProvider
IResponsesCompactionAdapter <|.. AzureLlmProvider
ITextCompletionsAdapter <|.. AzureLlmProvider
AzureLlmProvider --> AzureTextCompletionJson : native prompt and complete text result
AzureLlmProvider --> AzureTextCompletionStreamState : text/logprobs lifecycle only
AzureLlmProvider --> AzureReadStream : total SSE bytes before framing
IRealtimeAdapter <|.. AzureLlmProvider
AzureLlmProvider --> AzureRealtimeOptions : separate message policy
AzureLlmProvider --> IAzureRealtimeWebSocketFactory : borrowed handshake configuration
AzureLlmProvider --> AzureRealtimeConnection : native duplex only
AzureRealtimeConnection ..|> IRealtimeConnection
AzureRealtimeConnection --> AzureRealtimeTransport : owned bounded JSON frames
AzureRealtimeTransport --> WebSocket : owns socket only
AzureLlmProvider --> ResponseCompaction : complete native window
AzureLlmProvider --> HttpBodyReader : bounded raw compact and text body
ILlmCredentialSupport <|.. AzureLlmProvider
AzureLlmProvider --> AzureLlmOptions : snapshots API style/version/limit
AzureLlmProvider --> IAzureLlmTokenSource : borrows for External only
IAzureLlmTokenSource --> AzureLlmAccessToken : principal/token/expiry assertion
AzureLlmProvider --> LlmAdapterContext : complete bound target and credential
```

`AzureLlmApiStyle.V1` uses the caller's `/openai/v1/` root; dated style uses `/openai/` with an explicit nonempty version and deployment path for Chat. Responses uses the selected root's `responses` endpoint. No hostname, deployment-dot removal, historical channel dates or model-suffix heuristics apply. Only deployment/model placement and method stream mode change; native reasoning, tools, schema, filters, usage and unknown fields remain untouched.

External authentication is provider-owned. The borrowed source has a captured stable `BindingIdentity` (tenant/audience/auth configuration) and returns an immutable token carrying its asserted principal and expiry. Core fingerprints contain only the stable principal/configuration, never token content. The source must validate its actual principal and own login/refresh; the provider checks the assertion, source identity and expiry before sending. It calls the source once per explicit operation and adds no refresh retry, reauthentication, environment discovery or alternate-target attempt. Configuration drift requires a new provider and invalidates old Sessions; token rotation with the same principal retains complete-target affinity and original Responses ownership.

Requests are snapshotted before awaiting token acquisition. Conflicting unselected authentication defaults fail before send. Complete results wait for normal bounded UTF-8 body EOF, declared-length checks, response/client disposal and cancellation. `MaximumBodyBytes` bounds raw JSON/error bodies. Duplicate properties, malformed strings/encoding, truncated JSON and unexpected SSE media fail; root native errors preserve original body and HTTP status. The factory, token source and clock remain application-owned. Conversion is an explicit separate decorator with its existing strict loss rules; native Azure filter retention does not grant automatic cross-protocol equivalence.

Chat retains empty-identity annotations, unknown native metadata and per-choice original indices; the first possible finish starts a bounded tail buffer through filter/usage records, DONE, normal EOF and disposal. Responses preserves unknown events and holds completed/incomplete/failed/error without changing native status; missing/repeated/late terminals or changed response identity fail. Raw bytes are bounded before SSE line parsing; pending tail records and tracked choice indices have separate explicit limits. Tool/item/call IDs remain native, with no tool execution or argument aggregation. The new SSE binding identity/resource policies require fresh Sessions for the earlier JSON-only contract rather than silently rebinding. Core legacy fingerprints and conversion-v24 are unchanged. Cloud login, actual token refresh, live model verification and Responses WebSocket operations are not claimed.

Native compaction implements the existing optional adapter and requires the same explicit `ResponsesCompaction` target feature and response-ownership rules as the core contract. It uses the selected root's `responses/compact`, maps the actual deployment in the body and never injects `stream`. `MaximumCompactionRequestBytes` bounds final UTF-8 bytes before authentication; its nullable omitted form preserves previous default binding bytes, while explicit configuration changes implementation identity. The whole native output window, tool links and encrypted items remain unchanged; compaction IDs are not indexed as generated-response IDs. Raw compaction errors retain bytes/status/content type, including non-UTF-8 bodies. Actual target/method, body EOF/disposal, final cancellation and external token source identity/expiry are validated before successful publication. Explicit dated compaction roots/versions are offline routing profiles; live API-version acceptance remains unverified.

Azure Realtime implements `IRealtimeAdapter` and the existing raw native event/connection contracts; it does not reference the OpenAI provider or reuse Responses state. The selected v1 or dated API root forms one fixed WS(S) handshake, with actual deployment in a separately escaped `model` or `deployment` query and optional/required explicit version respectively. API Key uses an `api-key` header; External acquires a fixed-principal Bearer token once per explicit open. Source/factory stable identities and token expiry are guarded through handshake, before/after socket I/O and native event delivery. Drift fails and closes the owned socket; no credential refresh, background timer, reconnect or replay is added.

`AzureRealtimeTransport` is supplier-private bounded JSON framing with strict UTF-8/Unicode/duplicate-property parsing and explicit complete-message limits. `AzureRealtimeConnection` maps only known `session.update.session.model` / `response.create.response.model` selectors, retaining business model fields and all audio/tool/error/status/future data. Native response done/error events do not terminate the connection or imply success. Core's existing bound wrapper checks Session affinity; independent native calls and new connections never restore remote conversation state. Existing Azure constructor/default binding bytes remain unchanged; the additive explicit Realtime overload snapshots options/factory identity into a separate identity suffix. No supplier-peer reference, Compile Link, public canonical format or other-capability coordinator is introduced.

Azure native text Completions implements `ITextCompletionsAdapter` independently of Chat and Responses. The selected v1 root uses body model and `completions`; explicit dated roots use one escaped deployment segment in `deployments/{deployment}/completions` with an explicit version and no root body model. Native prompt/text/token batches, suffix/echo/logprobs, choice order/indices, filters/usage and unknown JSON stay unchanged. `AzureTextCompletionStreamState` owns text/logprobs generation and all-choice finishes; no Chat delta-based lifecycle or message conversion is reused. Every frame after first finish is held through DONE, EOF and async source/HTTP/client closure, with bounded total bytes, choices and tail count. Late text/logprobs, duplicate/invalid filter terminals, identity changes and late transport/authentication/cancellation failures cannot release that tail.

The nullable `MaximumTextCompletionRequestBytes` is checked before token acquisition and omitted from default option JSON to preserve existing bindings; explicit values enter identity. Raw native/HTTP errors retain original bytes/status/content type. Actual-method/target and full body shape/encoding/media/length are checked, while service/model/deployment availability and prompt semantics remain caller-owned. Existing API Key/External selection, immutable request snapshot and complete-target Session rules apply; native text IDs do not become Responses references. No cloud catalog, token refresh/retry, automatic protocol conversion, host or other-capability dependency is added.

## Vertex standard Gemini provider

`LLM.GoogleVertex` owns native Vertex Gemini/Claude JSON/SSE through the existing `IGeminiAdapter`, `IClaudeMessagesAdapter` and `ILlmCredentialSupport`. It references LLM, Infrastructure and standard HTTP, with no dependency on `LLM.Google`, Azure, Conversion, a cloud identity SDK or another capability. It adds no new core protocol or canonical message model. Supported Vertex dialects are listed in the provider README.

```mermaid
classDiagram
IGeminiAdapter <|.. GoogleVertexLlmProvider
IClaudeMessagesAdapter <|.. GoogleVertexLlmProvider
ILlmCredentialSupport <|.. GoogleVertexLlmProvider
GoogleVertexLlmProvider --> GoogleVertexLlmOptions : snapshots local policy and optional quota project
class GoogleVertexLlmOptions {
    +int MaximumBodyBytes
    +int MaximumBufferedTerminalEvents
    +int MaximumTrackedCandidates
    +string? ClaudeAnthropicVersion
    +int? MaximumTrackedClaudeBlocks
}
GoogleVertexLlmProvider ..> VertexStreamState : provider-local Gemini candidate lifecycle
GoogleVertexLlmProvider ..> VertexClaudeStreamState : native message and content-block lifecycle
GoogleVertexLlmProvider --> IGoogleVertexLlmTokenSource : borrows
IGoogleVertexLlmTokenSource --> GoogleVertexLlmAccessToken : principal/token/expiry assertion
GoogleVertexLlmProvider --> LlmAdapterContext : complete bound resource target
```

The caller supplies the versioned HTTP root and the full `UpstreamModel` resource: publisher form `projects/{project}/locations/{location}/publishers/{publisher}/models/{model}`, or tuned `projects/{project}/locations/{location}/endpoints/{endpoint}`. Components are validated/escaped individually. Resource project/location and native method are not inferred from hostnames/model suffixes or credential files. The existing complete-target fingerprint therefore includes project/location/resource identity without introducing a universal cloud coordinator or a loose model-plus-key pool. No resource management endpoint is added.

Only External credentials are supported. The application owns source login/scopes/refresh and the truth of its principal assertion. The provider captures stable source configuration, invokes it once per operation, verifies principal/source/expiry before send and never stores a short-lived token in Session. Optional quota-project header is explicit and fingerprinted; inherited unselected Key/project headers fail. Rotating tokens keep a Session; changing project/location/model/server/version/principal/provider settings rejects it. Factories, sources and clocks remain borrowed.

Native request snapshots precede token acquisition; only routed model and method stream flags are removed from Gemini's body. Tools/IDs, thought signatures, media, schema/thinking settings, safety, cached-content references and unknown fields remain native. This does not promise that a selected Vertex model accepts Developer API-only fields; the SDK never silently strips IDs or weakens schemas. Complete JSON uses strict bounded UTF-8, duplicate/escape/length checks and waits for EOF, disposal and cancellation. Original native errors and prompt blocks remain distinguishable from answer success. No generation retry, rerouting, file fetching, tool execution or implicit history replay is introduced.

Provider-local SSE state retains original sparse/default candidate indices, signatures, tools and unknown data without aggregation. The first candidate finish or prompt block starts a bounded tail buffer through usage/metadata, EOF, length checks and disposal; incomplete/filtered/future reasons stay native, with no synthesized success. Missing/repeated/reopened candidates, changed response/model identity and late errors fail before held terminals. Precise ProtoJSON int32/enum representations avoid float rounding or normalization. Raw bytes are bounded before line parsing, and pending terminal/candidate counts have separate explicit limits. The new SSE binding identity requires fresh Sessions for the prior JSON-only contract; core credential fingerprints and conversion-v24 are unchanged. Conversion remains a separate explicit decorator with existing strict loss rules; common text integration does not establish Vertex-specific tool/schema equivalence. Live cloud authentication/model verification and Live/Interactions remain unverified or unimplemented; separate Express and MaaS delivery is documented below. See the [provider matrix](../src/Asgard.Loki.LLM.GoogleVertex/README.md).

### Vertex Claude complete JSON

The same independent supplier implements the existing `IClaudeMessagesAdapter` complete JSON operation. The explicit caller protocol chooses `:rawPredict` with a full `projects/{project}/locations/{location}/publishers/anthropic/models/{model}` target, rather than guessing from model names or moving a Gemini Session. No new core protocol, provider dependency or universal cloud coordinator is added. Claude SSE uses its own provider-local message/block state described below.

Only routed model, method stream mode and the selected body `anthropic_version` change. Tools and error-result association IDs, signed/redacted thinking, media, output schema/cache blocks, usage and unknown fields remain native. A supplied conflicting/null/wrong-type version fails before token acquisition; no first-party Anthropic Key/version header is added, and inherited versions/Keys are rejected before send. The nullable `ClaudeAnthropicVersion` option defaults through omission to the native Vertex version, and is omitted from binding serialization when null. An independent legacy-byte test proves that unchanged Gemini options retain the preceding provider identity; explicit version configuration participates in binding. Core credential fingerprint algorithms and conversion-v24 are unchanged.

Both protocols reuse this supplier's borrowed token/factory/clock and bounded strict JSON transport, keeping complete-target/principal affinity, original HTTP/root errors, normal EOF/length/disposal and cancellation requirements. No generation retry, model mapping, history replay or tool execution is introduced. See the [Claude provider section](../src/Asgard.Loki.LLM.GoogleVertex/README.md#native-claude-complete-json).

### Vertex Claude native SSE

The explicit Claude adapter posts `stream=true` to the same bound resource's `:streamRawPredict`. Its provider-local state is independent of Gemini. It retains original sparse block indices, unique known tool IDs, partial JSON and signature deltas without assembling content or executing tools. Unknown blocks/deltas/events remain native; known block association/type, message start/stop and conflicting stop-reason boundaries are checked. Cumulative same-reason message deltas retain original usage records.

The first native stop reason starts a finite tail buffer. Native message stop and later ping/unknown metadata keep their order and wait for normal EOF/declared length, response/client disposal and cancellation. Native error before possible success remains a failed-terminal event, even before message start; native/platform errors after possible success fail without releasing held success. Untyped platform root errors preserve raw body/status. Read/disposal/cancellation failures and early consumer exit create no completion/retry/reconnection. No EOF-synthesized stop, reason normalization, signature reconstruction or tool execution is added.

Total raw bytes are bounded before SSE line parsing; the existing pending-tail limit applies. Nullable `MaximumTrackedClaudeBlocks` defaults through omission to 128, bounds total seen block associations and avoids allocating by index. Omitted policy preserves preceding Gemini/Claude JSON provider binding bytes; explicit changed policy participates in fingerprints and invalidates old Sessions. Core credential/protocol contracts and conversion-v24 remain unchanged. Native signed/opaque fidelity still does not establish cross-protocol equivalence or live model acceptance.

### Vertex Express explicit Gemini provider

`GoogleVertexExpressLlmProvider` is a separate Gemini/API-Key-only implementation in the same supplier package, with its own `GoogleVertexExpressLlmOptions`. It does not expose Claude or require an OAuth source. Standard provider construction/authentication/binding identities remain unchanged. The caller explicitly selects the Express provider, versioned root and `publishers/google/models/{model}` short resource; no project/region/model-name inference or account management is introduced.

```mermaid
classDiagram
IGeminiAdapter <|.. GoogleVertexExpressLlmProvider
ILlmCredentialSupport <|.. GoogleVertexExpressLlmProvider
GoogleVertexExpressLlmProvider --> GoogleVertexExpressLlmOptions : snapshots resource policy
GoogleVertexExpressLlmProvider ..> VertexStreamState : private native Gemini lifecycle
GoogleVertexExpressLlmProvider ..> VertexReadStream : bounded raw bytes
GoogleVertexExpressLlmProvider --> IHttpClientFactory : borrows
```

Selected Keys enter only `x-goog-api-key`, with no automatic URL/body credential. Same-kind defaults are overridden per request, while unselected Authorization/other Key/quota-project defaults fail before HTTP. Registration rejects unsupported credentials/protocols. Sessions bind complete Express target/resource, credential Key identity and local resource policy; changes reject prior Sessions without reselection. Existing core fingerprint algorithms and conversion-v24 are unchanged.

Native bodies/results retain full tools/IDs, thinking/schema/media/safety, exact values and unknown members. JSON and SSE use this supplier's strict bounded readers and native Gemini state, including delayed terminal/usage tails through normal EOF/length/disposal and final cancellation. The provider does not reinterpret standard resource names, fetch tokens/files, execute tools, reassemble signatures, infer model capabilities, retry or switch authentication/targets. Factories stay borrowed; operation HTTP resources are disposed. Explicit conversion is a separate fixed-upstream decorator with existing strict field/loss limits.

Sixty-seven additional offline cases verify independent complete wire/result and native SSE event goldens, header identity, snapshots, fixed-target/Key/configuration affinity, bounds/faults and common-text conversion. This adds no production package, capability dependency or universal cloud coordinator. See the [Express support and initialization](../src/Asgard.Loki.LLM.GoogleVertex/README.md#explicit-express-gemini-jsonsse).

## 2. Registration and lifecycle

```mermaid
sequenceDiagram
participant Caller
participant Extension as Capability extension
participant Builder as ILokiClientBuilder
participant Client as ILokiClient
Caller->>Extension: AddLLM / AddAudio / AddImage / AddEmbedding / AddRerank
Extension->>Extension: Validate and snapshot configuration
Extension->>Builder: AddModule(factory)
Caller->>Builder: Build()
Builder-->>Caller: ILokiClient
Caller->>Client: Capability extension property
Client->>Client: Create/cache registered module
Client-->>Caller: Capability client
```

Registration extensions target `ILokiClientBuilder`; access extensions target `ILokiClient`. Neither needs a reference to the entry implementation. Module factories are lazy and a module is cached per client. Duplicate registrations fail explicitly.

The client disposes factory-created modules that implement disposal, once each. Externally supplied providers, caches, coordinators and HTTP factories remain borrowed dependencies and caller-owned. Providers obtain request-local HTTP clients from `IHttpClientFactory`; request/response streams are disposed after use.

## 3. LLM contracts

The public surface is `loki.LLM.ChatCompletions`, `loki.LLM.Responses`, `loki.LLM.ClaudeMessages`, `loki.LLM.Gemini`, `loki.LLM.OllamaChat` and `loki.LLM.OllamaGenerate`, each with complete and streamed calls. Each owns native request/result/event contracts; they are distinct protocols, not aliases for one text-only message format. Claude has explicit `MaxTokens`. Gemini keeps its native `contents`, `systemInstruction`, `generationConfig` and tool structure; its actual model is encoded in the endpoint path, and method-selected streaming uses `:streamGenerateContent?alt=sse` rather than a body field. Ollama Chat has its own protocol flag (16), native messages/extensions and JSON/NDJSON transport; the four-protocol converter does not automatically support it. Existing default target protocol flags remain unchanged.

Requests have strongly named core fields and extension JSON parameters. Results own an independent JSON snapshot. Preserve unknown fields/events, input/output items, tools, reasoning, usage, cache controls, errors and original IDs. Only actual model mapping and the method-selected stream switch are changed. Extension parameters cannot override explicitly declared core fields.

The [LLM provider matrix](../README.md#supported-capabilities) lists the implemented protocols and transports. Each provider owns its authentication, including the Bedrock and Vertex integrations. Native providers preserve unknown events, signed reasoning and media. Claude streams require `message_stop` or an explicit error. Gemini streams require a terminal reason for each observed candidate or an explicit prompt block or error. Applications can register the conversion decorator when they need a different protocol.

```mermaid
classDiagram
class LlmClient {
  +ChatCompletions : IChatCompletionsClient
  +Responses : IResponsesClient
  +ClaudeMessages : IClaudeMessagesClient
  +Gemini : IGeminiClient
  +OllamaChat : IOllamaChatClient
  +OllamaGenerate : IOllamaGenerateClient
}
class LlmRoute {
  +Model
  +Targets
}
class LlmTarget {
  +Id
  +ProviderId
  +BaseAddress
  +UpstreamModel
  +CredentialId
  +Version
  +Protocols
  +Features : LlmTargetFeatures
}
class ILlmProvider {
  <<interface>>
  +Id
}
class IChatCompletionsAdapter {
  <<interface>>
}
class IResponsesAdapter {
  <<interface>>
}
class IResponsesCompactionAdapter {
  <<interface>>
  +CompactAsync()
}
class ResponseCompactionRequest {
  +Model
  +Input
  +PreviousResponseId
  +Parameters
}
class ResponseCompaction {
  +Data
  +Output
}
class ILlmSessionStore {
  <<interface>>
}
LlmClient --> LlmRoute
LlmRoute o-- "1..*" LlmTarget
LlmClient --> IChatCompletionsAdapter
LlmClient --> IResponsesAdapter
LlmClient --> IResponsesCompactionAdapter
IResponsesCompactionAdapter --> ResponseCompactionRequest
IResponsesCompactionAdapter --> ResponseCompaction
LlmClient --> IClaudeMessagesAdapter
LlmClient --> IGeminiAdapter
LlmClient --> IOllamaChatAdapter
LlmClient --> IOllamaGenerateAdapter
LlmClient --> ILlmSessionStore
IChatCompletionsAdapter --|> ILlmProvider
IResponsesAdapter --|> ILlmProvider
IResponsesCompactionAdapter --|> ILlmProvider
IClaudeMessagesAdapter --|> ILlmProvider
IGeminiAdapter --|> ILlmProvider
IOllamaChatAdapter --|> ILlmProvider
IOllamaGenerateAdapter --|> ILlmProvider
```

### Native Ollama Chat

```mermaid
classDiagram
IOllamaChatClient <|.. OllamaChatClient
OllamaChatClient --> LlmInvocation : complete target and Session
OllamaChatClient --> OllamaChatRequest : snapshot before await
OllamaChatClient --> IOllamaChatAdapter
IOllamaChatAdapter --|> ILlmProvider
IOllamaChatAdapter <|.. OllamaLlmProvider
OllamaLlmProvider ..|> ILlmCredentialSupport
OllamaLlmProvider --> OllamaLlmOptions : fingerprinted limits
OllamaLlmProvider --> OllamaChatResponse : native JSON
OllamaLlmProvider --> OllamaChatEvent : native NDJSON
OllamaLlmProvider --> OllamaChatState : per invocation
OllamaLlmProvider --> NdjsonReader : Infrastructure raw LF framing
IOllamaGenerateClient <|.. OllamaGenerateClient
OllamaGenerateClient --> LlmInvocation : independent protocol binding
OllamaGenerateClient --> IOllamaGenerateAdapter
IOllamaGenerateAdapter --|> ILlmProvider
IOllamaGenerateAdapter <|.. OllamaLlmProvider
OllamaLlmProvider --> OllamaGenerateState : independent per invocation
OllamaLlmProvider --> OllamaGenerateResponse : native response/context
OllamaLlmProvider --> OllamaGenerateEvent : native NDJSON
```

The native generate client uses protocol flag 32 and `OllamaGenerateRequest`, whose routed model is named and whose remaining fields use native extension JSON. This retains optional prompt omission versus empty/null and original suffix/system/template/context/images/think/format/options without a Chat wrapper. `IOllamaGenerateAdapter.GenerateAsync` and its explicit streaming implementation append `generate` to the configured API root. Generate state validates native response/model/done independently of Chat; only pure UTF-8/JSON/NDJSON/error utilities and request construction are shared within the provider. Returned context stays application-owned and is never automatically cached or replayed. Both operations use complete Session affinity, explicit credentials and delayed terminal publication. Provider implementation identity includes `generate-v1`, invalidating bindings from the preceding Chat-only contract; no new package/dependency or automatic protocol upgrade is introduced.

`LLM.Ollama` depends on LLM, capability-independent Infrastructure and standard HTTP. It implements explicit `POST chat` relative to the caller's `/api/` root, preserving proxy prefixes. `OllamaChatRequest` owns `Model`, `Messages` and extension parameters; `think`, `format`, `options`, `keep_alive`, images, tool IDs/object arguments/history and future fields remain native. Only method stream mode and configured actual model change. No model-name branch, model registry/download, tool executor, server or shared Embedding workflow is added. Native `/api/generate` is delivered through its own client and state below; cross-protocol Ollama conversion remains pending.

Anonymous authentication requires a stable explicit identity, per-provider support and no inherited default Authorization; selected API Key calls use their own Bearer value. Named clients and resource limits participate in implementation fingerprints. Session changes fail without reselection. Request-owned messages, responses and clients are disposed; factories/caches/coordinators remain borrowed.

Provider-local bounded readers retain exact UTF-8 JSON, numbers and unknown records; duplicate properties, invalid Unicode, malformed/truncated/late records and declared-length mismatch fail without trimming. Complete JSON requires a native terminal; NDJSON partials stay incremental and native done/error terminals wait for normal EOF and transport disposal. HTTP status/body and native error events remain distinct; no successful stop/usage/tool ID is synthesized. Stream error events expose `IsError`; a terminal event is not a claim of model or tool success. Cancellation, read/disposal failure and early consumer exit do not trigger retry or fallback. See the [provider matrix and independent offline evidence](../src/Asgard.Loki.LLM.Ollama/README.md).

The scheduling unit is a complete target, not one model with a pool of interchangeable keys. One public model may map to different servers, actual models, credentials and providers. Explicit protocol flags limit candidate selection. Public and upstream model identities are separate result metadata; original provider JSON is not rewritten to disguise its identity.

A new Session uses `ILlmTargetSelector`; an existing Session bypasses selection. A provider must use the target and credential already selected by the capability module.

### Optional native Responses operations

`IResponsesCompactionAdapter` is a separate optional provider contract. The OpenAI and Azure packages implement it; Ark and the conversion decorator do not advertise it. `IResponsesClient.CompactAsync` has a default unsupported implementation for compatibility with older caller-defined clients. The built-in client requires both native Responses support and `LlmTarget.Features.ResponsesCompaction`; target registration rejects a feature without its protocol/adapter implementation. New-session selection filters the explicit feature; after coordinated creation the actual winning binding is checked again. A previously bound target without the feature fails rather than switching to a capable target.

Compaction sends one native `/responses/compact` request, with model mapping and no stream switch. It accepts the native optional text/item input and optional `previous_response_id`; previous-response ownership, target identity, cache failures and cancellation use the same LLM-owned Session contract. The complete response/output window, encrypted state, retained items, tool links, usage and future fields stay unchanged. No automatic compaction, history retrieval/pruning, decryption or retry is introduced. A compaction result ID is not registered as a generated-response ID. The application chooses when and how to use the returned complete window in subsequent native calls.

`Features.None` is omitted from target JSON so adding this optional contract does not change the default basic-target fingerprint representation. Non-default feature declarations are fingerprinted; changing them invalidates affected bindings. Source compaction items remain hard failures in cross-protocol conversion even with `AllowLoss`, while native requests and same-protocol copies retain them.

Responses WebSocket is an optional extension. `IResponsesWebSocketAdapter` opens an `IResponsesWebSocketConnection` exposing metadata, raw JSON send, native `ResponseEvent` enumeration, explicit close and async disposal. `IResponsesClient.OpenWebSocketAsync` defaults to unsupported so existing custom clients remain valid. The built-in client resolves targets explicitly declaring `LlmTargetFeatures.ResponsesWebSocket`, validates the returned connection identity, and wraps the native adapter. `LLM.OpenAI` implements this extension; other providers and conversion decorators do not implicitly advertise it.

The internal bound connection never invokes first-binding resolution after opening: each send verifies the original binding still exists and matches exactly. A missing/replaced Session fails rather than binding a live socket to a new target. The handshake is also checked after its await; invalidated or mismatched connections are disposed. Known response lifecycle IDs are registered under the original Session after revalidation; creation/steering continuation and explicit cancellation response IDs must belong to it. The wrapper serializes writes, permits one active reader, preserves stream IDs and unknown/native JSON, and maps only the public alias on `response.create` to the fixed actual model. It rejects HTTP-only `stream`/`background` fields without silently removing them. Native transport adapters own framing, protocol terminal validation and socket resources; factories/stores remain borrowed. Socket lifetime is separate from logical Session lifetime, with no automatic reconnect, retry or event replay.

For native controls without an independent acknowledgement, bounded existing response records retain a bit recording the possibility of late uncorrelated errors. Known response controls remain lane-scoped; unknown-scope controls use one conservative connection bit. A normal generation terminal does not prove its control cannot still fail. Such ambiguous errors are preserved but never used to consume a new queued generation. Definitively unsent controls roll back their markers. No control transcript, input history or unbounded lane-history collection is added.

```mermaid
classDiagram
class IResponsesWebSocketAdapter {
  <<interface>>
  +OpenWebSocketAsync()
}
class IResponsesWebSocketConnection {
  <<interface>>
  +Metadata
  +SendAsync()
  +ReadEventsAsync()
  +CloseAsync()
  +DisposeAsync()
}
IResponsesWebSocketAdapter --|> ILlmProvider
IResponsesWebSocketAdapter --> IResponsesWebSocketConnection
IResponsesWebSocketConnection --> ResponseEvent
ResponsesClient --> BoundResponsesWebSocketConnection
BoundResponsesWebSocketConnection ..|> IResponsesWebSocketConnection
BoundResponsesWebSocketConnection --> IResponsesWebSocketConnection : wraps native adapter
BoundResponsesWebSocketConnection --> ILlmSessionStore : validate existing binding
```

`LLM.OpenAI` owns `IOpenAiResponsesWebSocketFactory`, its default `ClientWebSocket` factory, internal `ResponsesWebSocketTransport`, native connection and protocol state. Only the owning provider and its offline tests use these byte/frame/state details. Messages have explicit byte limits; fragmented text is assembled and strictly validated as UTF-8 before JSON parsing. Socket IO failures/cancellation abort the connection without retry; explicit close interrupts pending IO and disposal owns the returned socket, never the borrowed factory. No new package dependency or cross-capability transport abstraction is introduced.

`OpenAiResponsesWebSocketOptions` bounds message bytes, pending submissions and remembered response/event identities. Options are snapshotted; custom factory identity/options enter provider binding identity. Default configuration preserves the existing HTTP constructor signature and basic binding identity. HTTP client headers/settings are separate from the WebSocket factory's handshake configuration. Protocol state associates queued/active/terminal responses by lane and response ID, retains bounded event-ID history after creation or control completion, and checks real sequences/status/closure. A late/unknown-ID error cannot consume another queued create, and a completed control's ID cannot be reused for a new request. Steering acceptance is not a generated response: native automatic successors and caller-supplied required-input continuations are correlated without sending anything automatically. Unallocated steering failures can omit IDs. Native unknown events are preserved; recognized output types are an explicit set rather than a prefix heuristic. State is bounded and never contains a tool executor, history reconstruction service or global scheduler.

```mermaid
classDiagram
DefaultResponsesWebSocketFactory ..|> IOpenAiResponsesWebSocketFactory
IOpenAiResponsesWebSocketFactory --> WebSocket : transfers socket ownership
ResponsesWebSocketTransport *-- WebSocket
ResponsesWebSocketTransport --> JsonElement : bounded native message
OpenAiLlmProvider ..|> IResponsesWebSocketAdapter
OpenAiLlmProvider --> IOpenAiResponsesWebSocketFactory : borrows
OpenAiLlmProvider --> OpenAiResponsesWebSocketConnection : creates
OpenAiResponsesWebSocketConnection ..|> IResponsesWebSocketConnection
OpenAiResponsesWebSocketConnection *-- ResponsesWebSocketTransport
OpenAiResponsesWebSocketConnection *-- ResponsesWebSocketState
ResponsesWebSocketState --> OpenAiResponsesWebSocketOptions
```

### Explicit conversion extension

`Asgard.Loki.LLM.Conversion` is an optional LLM extension with a single project dependency on `Asgard.Loki.LLM`. It owns pure request/response conversion and single-call stream state. Its private conversion representation never replaces the four native contracts or crosses capability boundaries. This remains an embeddable SDK: no listener, HTTP relay endpoint, gateway administration, billing, tool executor or background orchestration is introduced.

`LlmConversionOptions.GeminiOutputFormat` explicitly selects the Gemini target envelope: `LegacyJsonSchema` preserves the current default wire body, `ResponseFormat` writes modern `generationConfig.responseFormat.text`, and explicit `LegacySchema` translates representable JSON Schema into typed `responseSchema`. Source modern text and legacy JSON Schema envelopes are recognized independently; conflicting text settings are rejected and unrepresentable media/unknown fields remain diagnosed. JSON Schema bodies are copied unchanged by default. A private `GeminiSchemaMapping` separately translates typed source input. `GeminiSchemaWriter` owns explicit typed output, exact int64 strings and double decimal-roundtrip validation; unavailable validation keywords hard-fail even with `AllowLoss`. Explicit open-object true is equivalent to the native default; closed/schema-constrained objects are not. Only annotation losses such as multiple examples can receive diagnosed consent. Private `OutputSchemaOrdered` carries the strict OpenAI text-format guarantee into recursive typed property ordering; other sources gain no invented guarantee. Typed function input reuses the reader. Independent `GeminiFunctionSchemaFormat` selects unchanged `parametersJsonSchema` by default or explicit typed `parameters`, reusing the writer without inventing a text-order guarantee for function arguments. Options and the `conversion-v25` algorithm identity enter Session fingerprints, so old conversion Sessions fail validation instead of being silently rebound. Native providers do not reference or inherit this policy.

Optional `LlmConversionTargetSettings` belongs only to the conversion package. `TargetSettingsValidator` checks final converted request fields, including configured defaults/replacements, against caller-declared efforts, native thinking modes, formats, explicit token ranges and control-field support. Violations hard-fail before provider IO even with `AllowLoss`. Missing declarations add no restrictions; missing request arguments are never filled or treated as known upstream defaults. This is not an account/model catalog, usage quota or native-request filter. Same-protocol/native branches and response/event content stay unchanged. `ConversionOptionsSnapshot` deep-copies and canonicalizes list sets at registration/per pure call; profiles enter complete-target implementation identity. Different profiles use separate configured converting providers/targets, not a runtime model-name policy lookup.

For targets declaring no assistant prefill, `AssistantPrefillPolicy` rejects a final assistant turn before HTTP. Explicitly loss-tolerant Responses conversion may omit only an assistant text suffix after an input turn, with a diagnostic and the original request retained. An independent opt-in encodes a Responses tool output string as Gemini's `response.output` when the string is not already a JSON object. Both policies participate in the configured binding without changing existing default binding bytes.

`GeminiToolHistoryPolicy` groups adjacent Responses calls and adjacent Chat/Responses results into Gemini turns. Parallel results are matched by ID and emitted in the original call order. Incomplete or interrupted result turns fail before HTTP. A target declaring `RequiresGeminiToolThoughtSignatures` rejects cross-protocol tool history in the current turn. Native Gemini history retains the original signatures.

```mermaid
classDiagram
LlmConversionOptions --> GeminiOutputFormat
LlmConversionOptions --> LlmConversionTargetSettings : optional caller declaration
ConvertingLlmProvider --> ConversionOptionsSnapshot : independent immutable lists
LlmProtocolConverter --> TargetSettingsValidator : final converted request only
TargetSettingsValidator --> LlmConversionTargetSettings : validate without mutation
AssistantPrefillPolicy --> LlmConversionTargetSettings : optional prefill compatibility
LlmProtocolConverter --> GeminiToolHistoryPolicy : normalize Gemini request turns
GeminiToolHistoryPolicy --> LlmConversionTargetSettings : optional signature requirement
ToolErrorMapping --> ConversionDocument : explicit Gemini tool text carrier
LlmConversionOptions --> GeminiFunctionSchemaFormat
LlmConversionOptions --> LlmHostedSearchTarget : explicit fixed target declaration
LlmProtocolConverter --> HostedSearchCodec : native request configuration only
HostedSearchCodec --> HostedSearchSettings : scope and access constraints
HostedSearchCodec --> HostedSearchRequest : private per-request intent
LlmProtocolConverter --> HostedSearchOutput : result diagnostics and opaque boundary
SourceStream --> HostedSearchOutput : known content positions only
class GeminiFunctionSchemaFormat {
  JsonSchema
  LegacySchema
}
class GeminiOutputFormat {
  LegacyJsonSchema
  ResponseFormat
  LegacySchema
}
ConvertingLlmProvider --> LlmConversionOptions : immutable snapshot
GeminiOutputMapping --> GeminiOutputFormat : explicit target envelope
GeminiOutputMapping --> GeminiSchemaMapping : typed source only
GeminiSchemaMapping --> GeminiSchemaInteger : exact ProtoJSON limits
ToolMapping --> GeminiSchemaMapping : typed function input
ToolMapping --> GeminiSchemaWriter : explicit typed function target
ToolMapping --> GeminiFunctionSchemaFormat : independent function dialect
GeminiOutputMapping --> GeminiSchemaWriter : explicit typed output
GeminiSchemaWriter --> GeminiSchemaInteger : exact int64 strings
GeminiSchemaWriter --> GeminiSchemaNumber : decimal roundtrip validation
GeminiOutputMapping --> ConversionDocument : private per-call data
```

```mermaid
classDiagram
class ConvertingLlmProvider {
  +Id
  +BindingIdentity
  -fixedUpstreamProtocol
  -options
}
class LlmProtocolConverter {
  +ConvertRequest()
  +ConvertResponse()
}
class LlmProtocolStreamConverter {
  +Push()
  +Complete()
}
class LlmConversionOptions {
  +AllowLoss
  +DefaultMaxTokens
  +DefaultSchemaName
  +TargetReasoningEffort
  +TargetThinkingBudgetTokens
}
ConvertingLlmProvider ..|> IChatCompletionsAdapter
ConvertingLlmProvider ..|> IResponsesAdapter
ConvertingLlmProvider ..|> IClaudeMessagesAdapter
ConvertingLlmProvider ..|> IGeminiAdapter
ConvertingLlmProvider o-- ILlmProvider : borrowed native implementation
ConvertingLlmProvider --> LlmProtocolConverter
ConvertingLlmProvider --> LlmProtocolStreamConverter
ConvertingLlmProvider --> LlmConversionOptions
LlmProtocolConverter --> LlmConversionOptions
LlmConversionResult --> LlmConversionContext : request-specific immutable state
LlmProtocolConverter --> ToolRequestCodec : explicit namespace and text encoding
ToolRequestCodec --> ToolConversionHistory : call ID and source identity validation
ToolRequestCodec --> ConvertedToolIdentity : separate namespace name and kind
ToolRequestCodec --> LlmConversionContext : bounded name and history maps
LlmConversionContext --> ConvertedToolBinding : immutable source and encoded identity
ConvertedToolBinding --> ConvertedToolIdentity
LlmConversionContext --> CustomToolTextCodec : strict complete response restoration
ConvertingLlmProvider --> LlmConversionContext : one call or stream only
LlmProtocolStreamConverter --> LlmConversionContext : matching request snapshot
LlmProtocolStreamConverter --> SourceStream : unchanged encoded protocol validation
SourceStream --> LlmConversionOptions : optional custom buffer and call bounds
TargetStream --> LlmConversionContext : restore custom item and input events
```

The caller explicitly registers the decorator and chooses a fixed upstream protocol; `LlmTarget.Protocols` describes exposed caller protocols. The decorator invokes the supplied native adapter on the target already resolved by LLM. It cannot select another server/model/key, nest another converting provider, retry or reconstruct history. A same-protocol invocation transparently uses the native adapter and leaves `Metadata.Conversion` null.

Explicit `EnableCustomToolConversion` encodes Responses free-text custom definitions/history into ordinary function structures for Chat/Claude/Gemini. `LlmConversionResult.Context` carries immutable request-local generated-name and historical-ID maps; matching complete-response and stream overloads restore calls. The provider keeps this context only for one call/stream, never on itself or in Session/cache. Ordinary/custom names remain distinct, wrappers accept exactly one string input, and historical ID reuse/context mismatches fail. Completed message/tool item metadata remains in OriginalData; unfinished history fails. The explicit custom-only Gemini result envelope is an object containing the original text; ordinary function results retain their native rules. Limits bound names, historical/returned calls and strict UTF-8 input/results. Grammar, program/async/deferred semantics and unknown tool fields remain hard failures. No prefix-based restoration, tool execution or shared business coordinator is introduced.

Independent `EnableNamespacedToolConversion` expands one-level Responses namespace function/custom definitions. Private immutable `ConvertedToolIdentity` compares namespace/name/kind as separate components; `ConvertedToolBinding` records the generated name. Root ordinary functions stay unchanged, root prefix lookalikes cannot collide with namespace tools, and same-name function/custom definitions remain distinct. `Context.MappedToolCount` counts encoded identities once, with overlapping namespace/custom subset counts. Namespace-only functions activate the same complete/stream restoration and resource bounds without requiring custom conversion. `ToolConversionHistory` consumes original call IDs and validates optional function-result name/namespace against the pending source identity; it never pairs by display name or strips metadata before checking it.

Nonempty group descriptions produce a precise loss diagnostic and require explicit consent; original grouping guidance is not injected into a function description. Global choice modes retain the tool set; unambiguous root named choices remain supported. Namespace-specific selectors, matching child-name selectors and allowed-tool subsets remain unsupported rather than being inferred from punctuation. Unknown/nested/deferred namespace fields are hard failures. The identity and separately bounded group tables remain within this optional LLM extension; no cross-capability coordinator, registry or authorization service is introduced. Native protocol calls preserve the full original structures.

`LlmProtocolStreamConverter(context)` creates independent single-use source/target state from the immutable request context. It validates the original encoded source document without rewriting it, then `TargetStream` writes restored custom items/input delta/input done/item done/final snapshots. Parameters remain buffered until a complete JSON wrapper passes validation; the decoded string is emitted as one custom delta. Ordinary functions retain their own argument events and text stays incremental. Missing source terminal/errors/wrong IDs fail without successful final events; explicit length/filter finishes remain incomplete. Source aggregation checks raw argument bytes (`6 * input limit + 64`) and the combined ordinary/custom returned-call count before appending state. These optional bounds apply only with an active mapped tool context; native/stateless stream behavior is unchanged. Context and stream state never cross capability-package boundaries.

All twelve off-diagonal protocol directions support the documented common subset for requests, single-candidate responses and streams. Complete Gemini ↔ Chat additionally maps all candidates/choices using the existing public APIs: source order/indices remain exact, candidate tools/finishes/citations are isolated, and response-wide usage is converted once. Duplicate/invalid indices and invalid later candidates reject the whole reply; Gemini candidateCount → Chat n request control is supported for complete calls and single-candidate streams, while the inverse count request and other multi-candidate targets remain unsupported. Multi-candidate Chat/Gemini streams are separately opt-in, as specified below. This private Conversion implementation adds no public contract, package reference or shared business coordinator; the existing UML boundaries remain unchanged. [The conversion package matrix](../src/Asgard.Loki.LLM.Conversion/README.md) defines the exact fields and limits. Unknown or non-equivalent fields fail with field-level diagnostics by default. Only caller-selected `AllowLoss` permits diagnosed omissions; opaque reasoning/signatures, cross-protocol response-chain/storage semantics, invalid arguments and ambiguous tool links remain hard failures. Remote media is not downloaded or assigned an invented MIME type. The original request is never mutated.

Converted complete results keep upstream JSON and request/response diagnostics in `LlmResultMetadata.Conversion`. Converted stream events keep the triggering source JSON and cumulative diagnostics; their generated event names/sequences are target-protocol metadata, not upstream SSE delivery identity. Text deltas are incremental. Tool argument fragments are accumulated and emitted only after complete JSON is available. Source transport failure, missing terminal, unsupported interleaving or inconsistent final output fails without emitting a successful terminal. Conversion does not resume streams or transfer native response IDs between incompatible stateful APIs.

The internal call tracker separates all observed IDs from pending results: a result consumes exactly one pending call, and an ID-less Gemini result requires a unique pending name. Generated IDs reserve explicit IDs from the whole request. Source stream state validates block closure, stable item identities, monotonic event sequences and done/final snapshots; target state rejects text that would overtake an unfinished tool. Independent usage tails are allowed after candidate completion, while repeated terminal events and post-completion content are rejected. An explicit length/filter finish remains incomplete in Responses items. Missing token counts are not fabricated for protocols that require them.

`EnableMultipleCandidateStreams` adds an explicit Chat/Gemini stream profile to the existing public conversion options; it does not create a universal message contract or another capability/provider package. Default false and nullable omitted limits preserve prior serialization/Session identities. Explicit mode/policies enter the existing binding. Same-protocol copies and the single-candidate defaults remain unchanged.

```mermaid
classDiagram
LlmProtocolStreamConverter --> CandidateStreamConversion : opt-in Chat/Gemini pair
CandidateStreamConversion --> SourceStream : common native identity and usage
CandidateStreamConversion "1" *-- "0..*" CandidateStreamBranch : dictionary by native candidate key
CandidateStreamBranch --> SourceStream : separate candidate lifecycle and tools
CandidateStreamBranch --> TargetStream : native target events
CandidateStreamConversion --> CandidateStreamBudget : shared input/output/diagnostic limits
CandidateStreamConversion --> LlmConversionOptions : snapshotted explicit policy
```

`CandidateStreamConversion` is private per-call conversion state. Native root identity is validated across candidates, while sparse candidate indices are restored only in target payloads. Every branch validates its own terminal/tools before any terminal batch is released. Buffered Chat tools and finishes follow first-seen candidate order; immediate text/atomic functions retain native arrival order. Repeated/reopened/missing finishes, changed identities, malformed or duplicate-key arguments, invalid Unicode and native errors/blocks fail. The provider invokes Complete only after full source enumeration, normal disposal and final cancellation. All target finishes and the optional single shared usage-only event are withheld until then; no synthetic SSE DONE or tool execution is added.

Nullable `MaxStreamCandidates`, `MaxCandidateStreamInputBytes`, `MaxCandidateStreamOutputBytes` and `MaxCandidateStreamDiagnostics` default to 128, 16 MiB, 4 MiB and 1024. Input bytes count cumulative compact logical source JSON serialization. Output bytes count a return batch's target JSON plus a complete original-source snapshot per result, including metadata-copy amplification. Existing grounding item/byte limits are shared across candidates. These SDK bounds are hard even with loss consent and do not define provider limits or billing. Diagnostics use a logical `$candidate[n]` prefix; they do not claim n is an original JSON array position. Native identity calls remain outside this profile, and existing citation profiles do not become general multi-candidate citation conversion.

Private reasoning conversion state separates effort, numeric budget, dynamic/off mode and requested summary/display. Qualitative levels map only where represented; numeric budget replacement requires an explicit target effort plus diagnosed loss consent. Caller-selected manual Claude budgets must fit the explicit output limit; model-specific support is not inferred from names. Private structured-output state carries the unchanged JSON Schema and wrapper metadata. OpenAI requires an explicit source/default schema name; unsupported metadata or enforcement changes remain diagnosed. Options belong to the conversion package, and the algorithm/options are fingerprinted into Session bindings.

Known descriptive response envelope fields and executed-request echoes are retained in the original upstream JSON, separately from converted content. They never become a new target request or continuation authorization. This classification is explicit and response-only; unknown business fields and opaque reasoning still follow strict conversion rules.

### Rich tool-result conversion boundary

Private `ToolResultMapping` keeps scalar strings distinct from content arrays and reuses private image/PDF payload mapping inside the original result container. The temporary private user-content role permits parsing user-provided tool data; it never emits a new user message, changes instruction authority or executes a tool. Text arrays map among Chat/Responses/Claude; image/PDF arrays map between Responses/Claude. Unknown fields remain diagnosed, while unsupported content/container kinds, explicit errors and opaque replay state fail rather than being coerced into another business result.

```mermaid
classDiagram
direction LR
class RequestReader
class ToolResultMapping
class ContentMapping
class InputFileMapping
class RequestWriter
class ToolCallTracker
RequestReader --> ToolResultMapping : native string or array
ToolResultMapping --> ContentMapping : private payload blocks
ToolResultMapping --> InputFileMapping : nested PDF payload
RequestWriter --> ToolCallTracker : consume original ID once
RequestWriter --> ToolResultMapping : same native result container
```

Request-local namespace/custom identity remains independent of content kind. Supported custom result arrays share the existing opt-in and identity map; their full JSON UTF-8 size uses `MaxCustomToolInputBytes`, with original string/key Unicode validation and a pre-serialization lower-bound check. No Gemini array wrapper is invented. Native Claude `is_error: true` requires the explicit Claude/Gemini format below; default policy and other target protocols retain hard rejection. Encrypted citations nested in valid tool-result text remain hard native-only boundaries even with ordinary loss consent. False remains equivalent to the normal native default; native JSON copies preserve all fields.

The call tracker also exposes private pending state to the Chat writer. Adjacent Responses calls are grouped into one Chat `tool_calls` turn; unrelated messages or a new turn before all pending results are consumed fail instead of producing invalid native ordering. Text after all results can remain a separate user message. This is protocol encoding/validation, not a history-reconstruction or agent loop. Rich history supports both complete and SSE model-reply calls without adding result-delta streaming.

### Explicit Claude/Gemini tool-error formats

The optional conversion package owns `LlmToolErrorFormat` and `LlmConversionOptions.ToolErrorFormat` / `MaxToolErrorBytes`. These describe request-history representation only. No public universal result model, native provider operation, tool executor or cross-capability dependency is introduced.

```mermaid
classDiagram
LlmConversionOptions --> LlmToolErrorFormat
RequestReader --> ConversionDocument : capture error format and limit
ContentMapping --> ToolCallTracker : resolve original ID and name
ContentMapping --> ToolErrorMapping : read native failure semantics
RequestWriter --> ToolErrorMapping : require equivalent target
ToolErrorMapping --> ToolErrorContent : strict bounded UTF8 and JSON
```

The default `NativeOnly` rejects both Claude `is_error:true` and Gemini root `functionResponse.response.error` during cross-protocol request conversion, even with loss consent. `GeminiResponseObject` declares Claude string content to contain the complete Gemini response object: all native error/output/business members and exact JSON values remain intact, and the object must contain non-null root error details. `GeminiErrorText` instead declares original Claude error text and a Gemini response with exactly one string error member. No JSON-looking text is guessed or parsed in the text format. Missing/null errors, malformed/duplicate JSON, mixed formats and rich Claude error arrays fail explicitly. Gemini error results carrying parts, willContinue or scheduling also hard-fail rather than losing media/continuation/execution semantics. JSON arrays inside Gemini error details stay business data and do not become media blocks.

Converted Claude errors regain `is_error:true`; Chat/Responses remain unsupported error destinations. A successful source result whose parsed object has a root error key cannot implicitly become a Gemini failure: `tool_result_error_semantics_conflict` is a hard boundary. Nested business keys are not interpreted. Existing pending-call validation still enforces original IDs/names, one-time consumption and parallel association before result conversion. No reordering or automatic history repair occurs.

The configured positive error-byte limit applies to raw error text and full compact JSON; strict Unicode and lower-bound checks precede expanded serialization. These are local conversion resource limits, not upstream quotas. Formats and bounds are immutable snapshots included in `conversion-v25` fingerprints; prior converting-provider Sessions fail rather than silently rebind. Native provider identities are unchanged. Independent complete fixtures and public SDK HTTP/SSE tests separately verify request history, model-error propagation and terminal suppression after late failures. See the [format matrix and limitations](../src/Asgard.Loki.LLM.Conversion/README.md#explicit-claudegemini-tool-errors).

### PDF input conversion boundary

Private `InputFileMapping` belongs to `LLM.Conversion` and handles user PDF request blocks across Chat, Responses, Claude and Gemini. It carries only the caller's inline Base64 or verified native URL reference plus an optional filename through private content blocks. Base64 validity is checked without materializing a decoded file; no public universal file model, file parsing service, resolver or cross-capability coordinator is introduced. Native providers and package dependencies are unchanged.

```mermaid
classDiagram
direction LR
class RequestReader
class ContentMapping
class InputFileMapping
class RequestWriter
RequestReader --> ContentMapping : native user blocks
ContentMapping --> InputFileMapping : explicit MIME and Base64
RequestWriter --> InputFileMapping : native target block
note for InputFileMapping "Private request-only mapping; no network or file store"
```

OpenAI filenames transfer between its two text protocols. A target without an equivalent field needs an explicit filename-loss diagnostic; Claude title/context/citation/cache controls are never invented as filename equivalents. Unknown fields and rendering detail retain diagnostics. Only explicit PDF MIME is supported by this mapping; bare Base64, incompatible types, malformed/empty data, ambiguous sources and non-user file roles fail. No MIME is inferred from extensions or payload sniffing. Native JSON preserves other formats and metadata.

Claude URL-PDF can be represented as Responses `file_url` without fetching it inside the SDK. Other URLs needing type/access resolution remain explicit failures. Provider file IDs and Gemini file references cannot be assumed portable even with loss consent; no hidden upload/download or credential borrowing is performed. Native identity copies retain those structures. Generated-file output, document formats beyond PDF/declared UTF-8 text and an optional explicitly borrowed resolver remain separate work; supported rich tool results reuse the PDF payload mapping described above. The current conversion identity is `conversion-v23`.

### Hosted search conversion boundary

`HostedSearchTarget` is an explicit enum declaration owned by the optional conversion package: disabled, Responses GA web search, classic Claude direct search, Gemini Google Search or Chat search-before-answer options. `AllowHostedSearchWithFunctionTools` independently declares the configured target's mixed-tool support. These values enter the conversion binding identity; no native provider references this policy. `HostedSearchCodec` separates one hosted tool before namespace/custom identity encoding, leaves ordinary function processing intact and appends a genuine native search declaration after request generation. Private `HostedSearchRequest` is request-local configuration, not a public model, executor, registry or standalone search capability.

The hosted-search mapping covers six request directions and explicit native tool choices. Common DNS allow lists and approximate location fields map only where supported. Unavailable access/scope/count/trigger constraints hard-fail even with ordinary loss consent; context-size guidance can receive an explicit diagnostic and consented omission. No model inference, location default, budget ratio, search query, tool removal to mask none, retry or target change is generated. Final target-setting checks still apply. Four additional Chat ↔ Responses/Claude request directions preserve required-search intent. Chat source options emit a named required search selector; Chat target options require named search or required/any with search as the only tool. Default/auto/none intent and Chat ↔ Gemini are hard trigger boundaries, including with ordinary loss consent. Chat function mixing is not enabled by the existing three-protocol combination flag. Nested Chat approximate locations translate to/from flat native locations; Chat/Responses context-size values transfer unchanged. No model name or search query is synthesized. Dynamic filtering and additional server tools remain separately audited native surfaces.

```mermaid
sequenceDiagram
participant Caller
participant Codec as HostedSearchCodec
participant Settings as HostedSearchSettings
participant Native as Native request JSON
Caller->>Codec: Explicit fixed-target declaration and source request
Codec->>Codec: Preserve required search; reject trigger mismatch
Codec->>Settings: Validate native location, context and constraints
Settings-->>Codec: Native configuration only
Codec->>Native: Chat options OR genuine tool and selector
Note over Codec,Native: No HTTP, model selection or tool execution
```

`HostedSearchOutput` identifies unrepresented execution/results/citations and generateContent grounding metadata at their native content positions, including history and streaming frames. The guard never scans arbitrary JSON keys inside function arguments or Schema. Known Claude search result/reference types and encrypted content/indices are hard native-only replay boundaries. Native copies bypass conversion and retain their JSON. Complete Web grounding ↔ Chat/Responses is mapped only with declared endpoint units as described below; the explicit single-text-part Responses ↔ Gemini stream profile is described below; broader result/stream mappings remain pending; request wiring with a substitute text reply is not live search or full conversation verification. The current conversion algorithm identity is `conversion-v25`; native providers version their own binding identities independently.

Private `ResponseCitations` maps complete Chat nested URL annotations and Responses flat URL annotations through private text blocks only. It preserves URL/title/order and unchanged-text indices. With default unknown units, rebasing still requires an ASCII prefix and range validation uses only a UTF-8 byte-length plausibility bound. Public `LlmCitationIndexUnit` and `LlmConversionOptions.OpenAiCitationIndexUnit` let callers declare verified endpoint behavior; they do not change endpoint behavior or infer model support. Private `CitationOffsets` then validates exact Unicode scalar boundaries and computes scalar/UTF-16/UTF-8 offsets without normalization. This scalar option is snapshotted and participates in `conversion-v23` binding. No public universal citation model, resolver or dependency is introduced.

Private `GeminiGrounding` maps complete Gemini Web grounding into those private citation blocks only when the target is Chat/Responses and its index unit is explicitly declared. It associates original native part/source indices, validates UTF-8 byte ranges and optional segment text, and preserves source/title/order/duplicates. Omitted Proto3 non-optional indices default to zero; explicit null or malformed values fail. Chat concatenation rebases by the declared unit; Responses retains block-local offsets. Unknown/query/display/confidence metadata, unsupported/missing source data and unassociated source/support entries are diagnosed separately. Broken ranges/associations are hard failures even with loss consent. No search call IDs, downloaded sources or tool execution are invented. Source JSON remains independent, and native identity conversion bypasses the mapper.

Private `GeminiCitationWriter` performs the complete reverse Chat/Responses → Gemini mapping only with an explicitly declared OpenAI index unit. It writes one Web chunk/support per annotation in original order, including duplicates, overlapping and empty ranges. Segment bytes and exact substring are computed through `CitationOffsets`; `partIndex` follows actual emitted text/function parts, skipping only blocks the target writer already diagnoses and omits. Non-HTTP(S) sources receive dedicated diagnosed loss rather than a fake Web URI. Unknown annotation fields retain source-reader diagnostics; invalid native ranges cannot be bypassed. No representable citations means no injected metadata. `LlmProtocolConverter.ConvertResponse` alone opts into this writer; `TargetStream.Complete` retains its default strict/consented citation boundary. The existing public scalar option is reused; no new abstraction, capability dependency, execution loop or supplier policy is added.

```mermaid
classDiagram
LlmConversionOptions --> LlmCitationIndexUnit : explicit endpoint declaration
LlmProtocolConverter --> GeminiGrounding : complete Gemini to OpenAI
LlmProtocolConverter --> ResponseMapping : opt in complete reverse mapping
ResponseMapping --> GeminiCitationWriter : complete OpenAI to Gemini only
GeminiCitationWriter --> CitationOffsets : declared unit to bytes
GeminiCitationWriter --> ConversionDocument : private citation blocks
GeminiGrounding --> CitationOffsets : verified byte boundaries
GeminiGrounding --> ConversionDocument : private citation blocks
ResponseCitations --> CitationOffsets : declared units
ResponseMapping --> ResponseCitations : native output fields
```

```mermaid
sequenceDiagram
participant Caller
participant Converter as LLM.Conversion
participant Guard as HostedSearchOutput
participant Mapping as ResponseMapping / ResponseCitations
Caller->>Converter: Convert complete native response
Converter->>Guard: Check execution and opaque replay state
Converter->>Mapping: Read private text and URL citations
Mapping-->>Converter: Native target + field/offset diagnostics
Converter-->>Caller: Converted result + original JSON
Note over Converter,Mapping: Complete mapping; declared Gemini to Responses stream profile is separate below
```

The verified Chat stream/request contracts do not provide matching citation fields. Complete-response support therefore does not automatically enable citation stream/history conversion. `SourceStream` continues to diagnose unrepresentable citations, and its complete snapshots are read under the same stream loss policy; it never fabricates a citation delta or a successful terminal after strict failure. Search execution and opaque replay data remain distinct from display-only citations.

### Converted Responses annotation integrity

Private `ResponseStreamAnnotations` retains bounded, per-call raw annotation state independently of the private text/tool conversion document. `SourceStream` validates output/item/content identity and closure; annotation indices may arrive out of order but cannot repeat. Source part/item/final snapshots must agree on every retained annotation field and order, including data the target cannot represent. The first authoritative snapshot may supply entries not observed as individual events; it is charged and range-checked just like event-originated entries. Loss consent never authorizes inconsistent source state or a successful terminal after truncation.

```mermaid
classDiagram
class LlmConversionOptions {
  +int MaxStreamAnnotations
  +int MaxStreamAnnotationBytes
}
LlmProtocolStreamConverter --> LlmConversionOptions
LlmProtocolStreamConverter --> SourceStream
SourceStream --> ResponseStreamAnnotations
SourceStream --> GeminiStreamGrounding : private per-call source table
ResponseStreamAnnotations ..> ResponseCitations
```

The new public scalar bounds default to 1024 unique annotations and 1 MiB of annotation JSON serialized to UTF-8 across all parts. Repeated matching completion snapshots are not counted twice. State uses sparse dictionaries, and overflow fails without dropping fields even under `AllowLoss`. `OpenAiCitationIndexUnit` also validates completed native URL ranges; unspecified units do not acquire guessed Unicode semantics. Options are captured and serialized into the `conversion-v23` binding identity; changed limits reject old conversion Sessions before HTTP. Native provider identities and same-protocol copy behavior remain unchanged. Target Chat citation streams and general Gemini layouts remain separately unsupported; the explicit Responses ↔ Gemini profile is documented below; no public universal citation model, media resolver, tool executor or shared capability coordinator is introduced.

`GeminiStreamGrounding` separately appends the original stream-wide groundingChunks and retains support snapshots. Chunk order and duplicate URLs remain native; support indices are never reset by frame or inferred from text. With the default disabled mapping profile, explicit int32/container/oneof and structural segment-order checks are made; missing global sources fail at source completion, without allocating by the highest index. Chunks plus supports share the existing count/serialized-UTF-8 byte limits. Metadata-only candidates may extend grounding after candidate finish without content/tools/a second finish. Without the explicit profile below, part/text offset binding and target citation generation remain unsupported; strict conversion keeps its grounding diagnostics, and consented loss cannot bypass malformed/unresolved/over-limit source state. Forty-nine additional offline cases include full native/request/lossy-target fixtures, fifteen public SDK cases and a real old-version Session rejection. No raw upstream model/account/search behavior is certified. The updated `conversion-v23` identity changes only converting-provider bindings; native providers and capability dependencies are unchanged.

### Explicit reverse citation stream

The existing SingleTextPart declaration also enables Responses → Gemini. SourceStream's Responses state validates original annotation/item/content indices, IDs and raw snapshots with ResponseStreamAnnotations. Canonical citations are copied into the private document only after final source snapshot consistency, keeping incremental text/tool comparisons separate from already validated annotations. TargetStream reuses ResponseMapping/GeminiCitationWriter/CitationOffsets, while private GeminiCitationStreamTarget checks the one-text-block association and independently bounds expanded source/support output. No public message/citation model or extra dependency is introduced.

```mermaid
classDiagram
LlmProtocolStreamConverter --> SourceStream : explicit Responses citation mapping
SourceStream --> ResponseStreamAnnotations : bounded raw identities and snapshots
SourceStream --> ResponseMapping : validated final native citations
LlmProtocolStreamConverter --> TargetStream
TargetStream --> GeminiCitationStreamTarget : layout and output limits
TargetStream --> ResponseMapping : native final grounding
ResponseMapping --> GeminiCitationWriter : original order and duplicate sources
GeminiCitationWriter --> CitationOffsets : declared source unit to UTF8 bytes
```

Text remains incremental; grounding/usage/finish is delivered only after upstream enumeration/disposal and final cancellation succeed. Multiple cited text blocks or tool layouts hard-fail rather than relabeling part identity; citation-free tools keep their existing behavior. Source annotations and target chunks plus supports have independent count/byte budgets, including under AllowLoss. Unknown fields retain diagnostics/original JSON, while malformed source state, bad ranges, truncation and late native/transport errors cannot release success. Fifty-four cases bring current conversion coverage to 1852 and overall coverage to 5489, still 28 packages. Conversion binding domain is now conversion-v25; exact native/core supplier identities remain unchanged, and v24 converting Sessions are rejected before HTTP. No hosted tool execution or live search acceptance is claimed.

### Explicit sequential text concatenation

The additive enum value GeminiGroundingStreamMode.ConcatenatedTextParts is scoped to Responses → Gemini. SourceStream's Responses branch additionally proves the original output/content key set and native part ordering before copying final citations; matching text alone does not establish identity. TargetStream tracks the order of nonempty text changes, allowing empty part starts without inventing content interleaving. Only the new mode enables these extra order/concatenation paths; default and SingleTextPart semantics stay unchanged.

```mermaid
classDiagram
LlmConversionOptions --> GeminiGroundingStreamMode : existing serialized scalar with new opt-in value
LlmProtocolStreamConverter --> SourceStream : prove native part key and order
LlmProtocolStreamConverter --> TargetStream : track nonempty text order
TargetStream --> GeminiCitationStreamTarget : prepare after source completion
GeminiCitationStreamTarget --> ResponseCitations : exact declared-unit prefix rebasing
GeminiCitationStreamTarget --> ConversionDocument : private cumulative text and citations
ResponseMapping --> GeminiCitationWriter : existing native byte ranges and source order
```

After successful source completion, the private working document combines only declared sequential text blocks, reusing ResponseCitations.Chat and Read plus the existing Gemini writer/offset codec. Original upstream JSON is not changed, no separators are added and message/part grouping is explicitly cumulative in the target. Tools, native part reversals and nonempty text interleaving fail rather than relabeling citations; invalid native index sets fail as source corruption. Source and expanded-output budgets and terminal/disposal/cancellation checks remain independent. New enum value 2 uses the existing snapshotted field, preserving exact default/SingleTextPart v25 binding bytes and previous enum values; mode changes participate in normal Session invalidation. No provider, capability dependency, business coordinator or execution service is added.

### Explicit text-file encoding

Public `LlmTextFileEncoding` and `LlmConversionOptions.TextFileEncoding` require a caller declaration before converting `text/plain`; `MaxTextFileBytes` independently bounds decoded UTF-8 bytes per file (1 MiB by default). `RequestReader` copies the immutable scalar options into the private `ConversionDocument` before reading content. `InputFileMapping` delegates only these declared pure-text files to private `TextFileMapping`; PDF byte handling remains separate.

```mermaid
classDiagram
LlmConversionOptions --> LlmTextFileEncoding : explicit UTF-8 declaration
LlmConversionOptions : +int MaxTextFileBytes
RequestReader --> ConversionDocument : per-request scalar snapshot
InputFileMapping --> TextFileMapping : exact text/plain only
TextFileMapping --> ConversionDocument : private file bytes and verified text
ToolResultMapping --> InputFileMapping : preserve result arrays and call IDs
TextFileMapping ..> RequestWriter : Responses / Claude / Gemini document blocks
```

Six request/history directions retain native file containers rather than replacing documents with message text. Chat file inputs are PDF-only under the official contract, so both Chat non-PDF source and non-PDF target conversion hard-fail. Responses uses a MIME-declared Base64 data URL, Claude uses its native `text` document source and Gemini uses inlineData. Unknown file/document settings and filename/title distinctions keep their loss diagnostics. Rich Responses/Claude tool-result arrays reuse the same mapping without inventing a user turn; error flags and Gemini multipart result boundaries remain intact.

Base64 syntax and decoded size are checked before allocation, followed by strict UTF-8 decoding; Claude raw strings undergo strict byte counting before encoding. Invalid Unicode, empty/missing/null data, source ambiguity, non-user roles and byte limits cannot be consented away. BOM, NUL, combining characters and newlines retain their original content. Other MIME/charset/office formats and provider-owned references remain separate work, with no hidden resolution, upload or model guessing. Both new scalar options enter the `conversion-v23` binding. One hundred new offline cases include complete independent native/golden/replay fixtures, 34 public SDK HTTP/SSE cases and boundaries/identity/immutability tests. No new package, dependency, universal file API or source fetch is introduced.

### Declared Gemini grounding stream mapping

Public `GeminiGroundingStreamMode.SingleTextPart` declares a fixed endpoint convention rather than universal Gemini semantics: one logical cumulative text part, segment byte offsets into that aggregate, and support records appended in arrival order. Responses ↔ Gemini streaming enables this profile, together with a declared `OpenAiCitationIndexUnit` describing the OpenAI endpoint. Missing units fail before upstream HTTP; default `Disabled`, other target pairs and native copies retain their own contracts. The scalar is snapshotted into the conversion binding, first introduced at v23 and currently v25; old converting-provider Sessions are rejected before HTTP.

```mermaid
classDiagram
LlmConversionOptions --> GeminiGroundingStreamMode : explicit fixed endpoint convention
LlmConversionOptions --> LlmCitationIndexUnit : OpenAI endpoint unit
LlmProtocolStreamConverter --> SourceStream : enable only Gemini to Responses
SourceStream --> GeminiStreamGrounding : append immutable source and support snapshots
GeminiStreamGrounding --> GeminiGrounding : map after normal source completion
GeminiGrounding --> CitationOffsets : exact aggregate byte ranges
GeminiGrounding --> ConversionDocument : private text citations
TargetStream --> ConversionDocument : native annotation events and identical final snapshots
```

Text deltas still emit immediately; source EOF plus resource disposal must succeed before the provider calls converter completion. `GeminiStreamGrounding` then validates one pure-text block, original source indices, byte ranges and optional segment text through the shared complete mapper. Multi-part/non-text/tool layouts or nonempty rendered-part links hard-fail even with loss consent. No repeated-text search, part guessing or URI deduplication occurs. Source chunks plus supports and expanded target annotations independently use the same configured count/serialized-UTF-8 byte bounds. Empty known confidence/rendered arrays normalize only inside the private mapper; nonempty confidence/query/display/unknown fields retain diagnostics and original JSON.

`TargetStream` emits native Responses annotation-added indices/sequences before text/part/item done and the response terminal. The same annotations appear in every completed snapshot; explicit length/filter finishes remain incomplete. `ConvertingLlmProvider` checks cancellation at source enumeration boundaries and before each delivered converted event, including final events. EOF/disposal failure, cancellation or invalid source state cannot precede a successful terminal. Standalone converter callers own correct invocation of `Complete` after source success. Fifty-four new offline cases include independent full native/golden fixtures, three declared units, cross-parser lifecycle checks, immutable snapshots, resource/layout/field boundaries, binding and eighteen public SDK cases. Other citation stream/history pairs remain separate; no universal message API, tool executor, HTTP listener or capability/provider dependency is added.

### Explicit LLM authentication kind

`LlmCredentialKind` belongs only to LLM. The existing two-argument credential constructor remains nonempty API Key authentication; the explicit `Anonymous(id)` factory creates a stable no-authentication identity without a readable Key. `ApiKey` throws for this kind, protecting direct legacy adapter paths. API Key JSON/default formatting remains compatible, and no secret enters serialized credentials or Session bindings.

```mermaid
classDiagram
LlmCredential --> LlmCredentialKind
LlmConfiguration --> LlmCredential : validate every configured target
LlmConfiguration --> ILlmCredentialSupport : optional native support declaration
ILlmProvider <|.. ConvertingLlmProvider
ConvertingLlmProvider ..|> ILlmCredentialSupport
ConvertingLlmProvider --> ILlmProvider : delegate fixed upstream support
LlmConfiguration --> LlmSessionBinding : same API Key domain or separate anonymous domain
```

Providers without the optional support contract remain API-Key-only. All configured targets must match their selected credential kind during module registration, before resolution/cache/HTTP activity; no fallback or endpoint/model inference is added. A converting provider delegates the fixed native support declaration, independently of conversion loss policy. Credentials remain immutable and collections are captured.

API Key fingerprint bytes are unchanged. Anonymous fingerprints use a distinct prefix domain and include the complete serialized target plus provider identity, preserving server/model/logical credential identity/protocol/version binding. Switching authentication kind or target semantics invalidates existing Sessions rather than rebinding them. Twenty-five core, nine converting and six direct OpenAI offline cases verify this behavior, including real legacy cache entries and coordinated concurrent first binding.

This credential prerequisite is now used by the separate native Ollama Chat client/provider described above; cloud refresh/signing remains pending. Native adapter header/default handling stays provider-owned, with 159 additional Ollama Chat/generate transport/public-SDK tests. Entry/abstractions, other capabilities and borrowed HTTP factory/cache ownership remain unchanged; existing four-protocol conversion still has its own declared matrix.

## 4. LLM Session and cache

### External LLM authentication identity

`LlmCredentialKind.External` and `LlmCredential.External(id, principalIdentity)` are LLM-owned explicit identity contracts. They contain no token source or short-lived access token. `ApiKey` throws for this kind; `PrincipalIdentity` throws for other kinds, and is ignored by default JSON/formatting. Credential/principal references are required and strict-UTF-8-validated at registration. Only providers explicitly declaring external-kind support can receive these targets; fixed converting upstreams delegate that declaration.

```mermaid
classDiagram
LlmCredential --> LlmCredentialKind
LlmCredential : +External(id, principalIdentity)
LlmCredential : +PrincipalIdentity
LlmConfiguration --> ILlmCredentialSupport : validate every target
LlmConfiguration --> LlmSessionBinding : structured external principal fingerprint
ConvertingLlmProvider --> ILlmCredentialSupport : fixed upstream declaration
```

API Key and anonymous fingerprint bytes remain unchanged. External fingerprints use their own prefix and JSON-encoded target/principal/provider components, retaining unambiguous boundaries even when principal or implementation text contains newlines. Principal/kind/configuration changes reject old Sessions; externally refreshed tokens are deliberately absent from core/cache metadata. This does not acquire tokens, sign cloud requests, probe endpoints or add a shared authentication coordinator for other capabilities. Cloud sources and SDK dependencies belong in their capability-specific provider packages, remain borrowed and must enforce the declared principal identity. Thirty-eight new offline cases verify identity/getter/serialization guards, all kind transitions, legacy caches, separator isolation, snapshots, coordinated first binding, conversion delegation and direct Key-only operation rejection; no real authentication is performed.

### Original JSON encoding before snapshots

The private LLM-owned `LlmJsonInput` validates original native DOM strings/property names, extension `JsonElement` string escapes and named model/response fields before public clients serialize a snapshot. All six native protocol clients use it; Responses compaction and bound WebSocket sends also validate before snapshot/cache/send. This prevents malformed UTF-16 from being replaced before the converter sees original tool/error identity. Configuration and fingerprint identity strings and call Session IDs use the same strict UTF-8 check. Valid fingerprint bytes, native fields and borrowing/coordination rules remain unchanged.

```mermaid
classDiagram
ChatCompletionsClient ..> LlmJsonInput
ResponsesClient ..> LlmJsonInput
ClaudeMessagesClient ..> LlmJsonInput
GeminiClient ..> LlmJsonInput
OllamaChatClient ..> LlmJsonInput
OllamaGenerateClient ..> LlmJsonInput
BoundResponsesWebSocketConnection ..> LlmJsonInput
LlmConfiguration ..> LlmJsonInput
LlmInvocation ..> LlmJsonInput
```

The guard is a private pure encoding utility, not a public universal message model, cross-capability coordinator or native schema validator. It does not normalize valid text, fetch data, change stream/terminal behavior, retry calls or inspect business properties through reflection. Custom `JsonValue`/converter serialization remains caller-owned. Raw direct provider/adaptor serialization outside this public-client boundary remains provider-owned. Sixty-five new offline cases exercise original malformed tool/error strings, exact valid Unicode/data, pre-cache failure, complete/streaming and optional operations without actual HTTP/model/Redis calls.

Calls explicitly supply a stable SessionId. Authorization and Session ownership isolation belong to the caller. Use a deployment/application-specific cache prefix.

```mermaid
sequenceDiagram
participant LLM as LLM client
participant Store as Session store
participant Lock as Shared coordinator
participant Selector
participant Provider
LLM->>Store: Get(SessionId)
alt Existing binding
  Store-->>LLM: Original target and fingerprint
else New binding
  LLM->>Selector: Select compatible candidate
  LLM->>Store: GetOrCreate(candidate)
  Store->>Lock: Acquire shared lease
  Store->>Store: Re-read and create only if absent
  Store-->>LLM: Final winning binding
end
LLM->>LLM: Validate model, protocol, target and previous response ownership
LLM->>Provider: Invoke bound target
Provider-->>LLM: Original result/event
LLM->>Store: Record response ownership / refresh binding
```

- `DistributedCacheLlmSessionStore` depends on `IDistributedCache`, not a concrete Redis client or the wider Asgard framework.
- Plain cache Get/Set is not atomic. First binding requires `ILlmSessionLock` / `ILlmSessionLease`; a production multi-process implementation must use shared distributed coordination and signal lease loss. Operations observe the lease cancellation token.
- This coordination contract is an integration point, not a bundled Redis-lock implementation. Unit tests use a test-only in-process coordinator with `MemoryDistributedCache`.
- Bindings include public model, protocol, target ID and a fingerprint of connection/model/credential/provider/version identity. `ILlmProvider.BindingIdentity` includes the adapter implementation; the conversion decorator additionally includes wrapped identity, fixed upstream protocol, algorithm version and conversion options. API Keys are never stored in bindings. Changing an existing target's semantics invalidates its old Sessions. Existing bindings from before implementation identities were fingerprinted require new Sessions or caller-managed expiration/removal; they are never silently rebound.
- All first-call competitors re-read under coordination and use the actual winner before invoking a model.
- Preserve original response IDs and associate them with their Session. Unknown, expired or foreign `previous_response_id` values fail; they never trigger random new routing.
- Multiple recorded response IDs may be used for branches. A Session is not limited to its latest response.
- Bindings and response records use sliding cache expiration; the default is 24 hours. Retention is bounded by cache/provider lifetimes, not promised forever.
- Existing-target removal, configuration/key changes and cache failures are explicit errors. Never fall back silently or automatically resend a generation whose outcome is unknown.
- Do not force store=true, reconstruct history, summarize messages, change instructions or discard cache/reasoning fields.

Redis preserves logical routing identity, not TCP state or provider prompt caches. Distributed coordination during failover and real cross-process behavior require separate integration verification. The library does not implement durable request idempotency, event replay or reconnecting subscriptions.

## 5. Audio

Audio owns `AudioClient`, `ISpeechClient`, `ISpeechAdapter`, speech routes and audio results. It does not reuse LLM orchestration or Session state.

Optional `INativeSpeechAdapter` extends the existing adapter with an explicit native JSON method. Capability-owned `NativeSpeechRequest` carries the public route Model and unchanged native parameter dictionary; `NativeSpeechResult` aggregates bytes/frames without a guessed format. `ISpeechClient.GenerateNativeAsync` / `StreamNativeAsync` have default unsupported implementations so existing external clients remain source compatible. The convenience string-based request and its methods are unchanged. Native field/type and wire validation remain supplier responsibilities, not a universal speech model.

```mermaid
classDiagram
ISpeechAdapter <|-- INativeSpeechAdapter
ISpeechClient <|.. SpeechClient
SpeechClient --> SpeechRoute : existing complete target set
SpeechClient --> ISpeechAdapter : convenience request
SpeechClient --> INativeSpeechAdapter : explicit native JSON only
INativeSpeechAdapter --> NativeSpeechRequest
INativeSpeechAdapter <|.. OpenAiSpeechAdapter
OpenAiSpeechAdapter --> OpenAiSpeechOptions : fixed native target
OpenAiSpeechAdapter ..> OpenAiSpeechSse : internal speech event state
OpenAiSpeechSse ..> SseReader : shared Infrastructure framing
SpeechClient --> NativeSpeechResult : native ordered bytes and frames
```

The core snapshots native JSON independently of mutable dictionaries/documents, reserves root `model`, rejects Undefined and checks that every configured route target supports the optional contract before selection. It never filters targets or falls back to another protocol/provider. Registration snapshots, existing selection state and borrowed target ownership remain Audio-owned; no LLM Session, distributed cache or other capability dependency is introduced. A supplier/native route must use a payload compatible with every configured target; the core does not translate dialects.

`Audio.OpenAI` implements the optional native adapter and convenience mapping for `POST audio/speech` binary audio or explicitly selected SSE. Its fixed target binds API root, actual model, credential, optional organization/project and named borrowed HTTP factory. JSON snapshots preserve native custom voice objects, unknown fields and omission/null; convenience SampleRate/nonempty AudioParameters fail explicitly because there is no verified mapping. File transcription/translation use a separate adapter described below. Successful binary completion means a nonempty normal HTTP EOF, observed Content-Length consistency and successful stream/response/client disposal; it cannot certify codec validity or detect an otherwise normal early EOF when length is absent. Binary Data/Frames explicitly contain SDK `http_audio` metadata and cumulative counts, not invented upstream JSON or usage. SSE envelopes use `transport: sse`, complete native JSON under data, exact raw_data, SSE name/ID/retry and target/HTTP metadata. Speech delta audio is decoded from native Base64 once; unknown events/fields are retained without guessed audio or completion. One speech.audio.done with unchanged native usage, normal strict UTF-8/event/length completion and transport disposal are required before success. Duplicate/late data, error events (even after a held done), incomplete tails, cancellation or disposal failures cannot first publish success. SSE framing uses the shared Infrastructure parser with opt-in strict UTF-8; its default behavior for existing providers is unchanged. Pure Audio state and the provider have no other capability/provider dependency or shared business coordinator.

Common and native streams share a private completion guard. Nonterminal chunks are immediate; the original terminal chunk is held until source enumeration and disposal finish successfully. Extra/duplicate chunks, missing completion, tail/disposal errors and cancellation fail without first exposing success. This buffers one terminal chunk only, retaining its audio/metadata once; it does not reconstruct history or invent an application-level end marker from EOF. Thirty-eight offline core cases include 35 new regressions across both paths, optional-client source compatibility, snapshots, non-failover and borrowed ownership. No bundled native JSON supplier, binary/SSE protocol or live speech call is implemented by this core contract.

The first provider implements Volcengine V3 HTTP chunked TTS. Its API Key or legacy app/token credentials and resource ID are configured independently of Ark LLM. Do not assume one key authorizes every vendor product.

Return ordered decoded audio chunks plus complete raw metadata. Aggregate results only after an explicit upstream completion code. Preserve subtitle, usage and unknown frames. Invalid Base64, business errors, unexpected data after completion and truncated streams fail explicitly.

### Native file operations

Here “file operations” means audio-file transcription and translation. Uploads are inference-request inputs; generic provider file management and model fine-tuning jobs are not implemented.

Audio also owns AudioFileRequest, AudioUpload, ordered AudioMultipartField values, AudioFileResult, AudioResultMetadata, AudioFileUpstreamException and AudioTranscriptionEvent. These contracts separate file transcription and translation from speech synthesis; they do not introduce a new capability/package or a common LLM workflow. Audio.OpenAI implements native multipart file results and explicit transcription SSE.

```mermaid
classDiagram
AudioClient --> AudioTranscriptionClient
AudioClient --> AudioTranslationClient
AudioTranscriptionClient --> AudioTranscriptionRoute
AudioTranslationClient --> AudioTranslationRoute
AudioTranscriptionClient --> IAudioTranscriptionAdapter
IAudioTranscriptionAdapter <|-- IStreamingAudioTranscriptionAdapter
AudioTranslationClient --> IAudioTranslationAdapter
AudioFileRequest --> AudioUpload : borrowed current-position stream
AudioFileRequest --> AudioMultipartField : ordered repeated native text
IAudioTranscriptionAdapter --> AudioFileResult
IAudioTranslationAdapter --> AudioFileResult
IStreamingAudioTranscriptionAdapter --> AudioTranscriptionEvent : complete native JSON and SSE identity
IStreamingAudioTranscriptionAdapter <|.. OpenAiAudioFileAdapter
IAudioTranslationAdapter <|.. OpenAiAudioFileAdapter
OpenAiAudioFileAdapter --> OpenAiAudioFileOptions : fixed native target
OpenAiAudioFileAdapter ..> AudioFileUpstreamException : raw failure bytes and HTTP status
OpenAiAudioFileAdapter ..> OpenAiTranscriptionSse : provider-local native events
OpenAiTranscriptionSse --> OpenAiTranscriptionState : bounded per-call segment identities
AudioFileUpstreamException --> AudioTranscriptionEvent : optional original error event
```

AudioOptions has independent optional SpeechRoutes, TranscriptionRoutes, TranslationRoutes and TaskRoutes; at least one must be configured. Existing speech initialization/interfaces stay compatible, and accessing an unconfigured operation fails. File configurations/target arrays are copied at registration. Each file-operation client/model route owns its selection state, selecting one complete adapter without retry/failover or shared conversational Session. Stream requests validate every target's optional streaming support before selection; no target filtering occurs.

AudioFileRequest snapshots route/file metadata and literal text fields while borrowing the original stream at its current position. Streams are excluded from JSON serialization and validated as readable at dispatch. The core never opens filenames, inspects length/position, buffers/rewinds uploads or closes borrowed streams/targets. Native repeated part names, order, empty/raw values and nested/array part syntax remain unchanged. Root model/file overrides, null fields/values and header controls fail locally; native multipart encoding and semantic field validation belong to the provider. AudioFileResult copies raw response bytes and content type without inventing a transcript schema; adapters validate native success/error/format rules. AudioTranscriptionEvent clones full JSON/SSE identity and carries the adapter's protocol completion marker. The core holds at most the original terminal until enumeration/disposal succeeds; extra/missing terminals, tail errors or cancellation cannot first expose success. It does not merge deltas, map supplier timestamps/speakers, guess completion names, or add translation streaming without a native contract. Eighty-four offline file tests complement the 38 speech tests; these 122 core tests do not certify HTTP multipart or a live recognizer.

OpenAiAudioFileAdapter uses separate fixed file-target options rather than borrowing Speech/LLM model or credentials. It snapshots literal multipart fields, binds model/file once and reads caller-owned uploads only from their current position. Private HttpContent has unknown computed length, never queries/seeks the source, leaves it open on disposal and rejects repeated serialization. Request/control validation precedes HTTP; nonstream methods preserve false/omission, while the explicit streaming method adds true only when absent and rejects a conflicting false. Complete raw JSON/text/subtitle bodies and content type are returned after normal read/length/resource completion, with no segment/word/speaker normalization or usage arithmetic. Native JSON success requires an unambiguous UTF-8 object/text for known formats; all native HTTP/business errors preserve actual status, content type and raw bytes in AudioFileUpstreamException. Unknown response encoding in text/error bodies is not replaced. Ninety-nine offline native file tests compare five complete independent serialized multipart goldens and original response bytes, plus upload/download/error/cancellation/disposal and no replay/failover cases. Speech's 173 protocol cases and the 122 Audio core cases remain separate from those file-provider tests. Additional supplier support is documented in each provider section; no live recognizer/translator or semantic quality is certified.

OpenAiTranscriptionSse preserves complete native JSON/GetRawText and independent SSE name/id/retry in AudioTranscriptionEvent. Provider-local state tracks at most MaxTrackedTranscriptionSegments unique pending/completed ids per call (default 100,000); id uniqueness, closed references at done and no reopened/completed-segment deltas are checked without combining text or speaker ranges. Interleaving and overlapping segment times are allowed. Optional logprobs/languages/usage and unknown fields/events remain original; finite known numeric types and exact decimal range/byte-integer comparisons do not rewrite native values. Unknown usage variants are retained without counter arithmetic. One native transcript.text.done is held until strict UTF-8/SSE/length EOF and stream/response/client disposal all succeed. EOF, generic [DONE], duplicate/late data, unresolved identities, read/disposal/cancellation failures and native errors cannot first expose success. AudioFileUpstreamException optionally retains the complete original native error event/target/SSE identity; ordinary HTTP errors retain full bytes and leave that optional event null.

## 6. Images

Images own `ImageClient`, `IImageGenerationAdapter`, image routes and image results, without LLM or audio dependencies.

The OpenAI provider implements `POST /v1/images/generations` and its SSE generation events. Preserve partial/final image data, URLs, revised prompts, usage and unknown JSON. Public route names and actual image models are distinct. Parameters such as format, quality, size, count, compression and transparency remain caller-selected.

Base64 decoding is explicit and format-preserving. Return URLs without downloading them. Availability of streaming and individual parameters is determined by the actual upstream model/account.

Native editing has separate `ImageEditRequest` JSON and `ImageMultipartEditRequest` upload contracts, exposed by `EditAsync` and `EditMultipartAsync`. Optional `IStreamingImageEditAdapter` adds their explicit streaming counterparts. `ImageOptions.EditRoutes` selects complete editing targets independently from generation routes; either operation can be configured alone. Registration copies configuration/target arrays, and the module factory builds independent client selection state. Each editing model owns its target counter. There is no retry, capability filtering, automatic JSON/multipart conversion or shared LLM/Audio coordinator.

```mermaid
classDiagram
ImageExtensions --> ImageConfiguration : registration snapshot
ImageConfiguration --> ImageClient : fresh module per client
ImageClient --> ImageEditingClient : editing operations
ImageEditingClient --> ImageEditRouteState : per-model selection
ImageEditRouteState --> IImageEditAdapter : one complete borrowed target
IStreamingImageEditAdapter --|> IImageEditAdapter
IImageEditAdapter --> ImageEditRequest : native JSON
IImageEditAdapter --> ImageMultipartEditRequest : ordered uploads and optional mask or markup
ImageMultipartEditRequest --> ImageUpload : independent borrowed streams
ImageMultipartEditRequest --> ImageMultipartField : literal repeated text
IImageEditAdapter --> ImageGenerationResult : full native image response
IStreamingImageEditAdapter --> ImageEditEvent : native JSON and SSE identity
OpenAiImageEditAdapter ..|> IStreamingImageEditAdapter
OpenAiImageEditAdapter --> OpenAiImageOptions : explicit fixed target
OpenAiImageEditAdapter --> ImageEditUpstreamException : raw HTTP or business failure
OpenAiImageAdapter ..|> IImageGenerationAdapter
OpenAiImageAdapter --> ImageUpstreamException : native generation failure
ImageUpstreamException --> ImageGenerationEvent : optional original SSE error
OpenAiImageAdapter --> ImageNativeJson : pure container validation
OpenAiImageEditAdapter --> ImageNativeJson : pure container validation
OpenAiImageAdapter --> OpenAiImageOutputOptions : known format constraints
OpenAiImageEditAdapter --> OpenAiImageOutputOptions : known format constraints
```

JSON extension values are cloned without downloading references or resolving file IDs. Multipart snapshots preserve original image order, separate mask and markup roles, names/content types and literal repeated/empty fields. Every file slot requires a distinct readable stream. The core neither reads nor queries length/position, rewinds, opens filenames, decodes media or disposes borrowed uploads/adapters. Part encoding, eligibility and format constraints belong to the provider. OpenAI accepts one of mask or markup in either native form; the Azure adapter rejects a markup upload before I/O. The existing `ImageGenerationResult` preserves the common complete image response container, without falling back to generation.

Editing streams require every configured target to implement the optional interface before selection. `ImageEditEvent` retains full JSON, metadata and SSE name/id/retry plus an adapter-confirmed completion marker. Only the original terminal is held until source enumeration and disposal succeed; absent/duplicate/late events, tail errors and cancellation cannot first expose success. Unknown names and EOF never imply completion. Generation retains its separate event contract and native provider state/guards described below. Ninety-six offline core tests verify custom-adapter routing, snapshots, ownership and terminal boundaries. No HTTP multipart, real image or model-quality verification is claimed by the core tests.

`OpenAiImageEditAdapter` implements native JSON and multipart nonstream edits within Image.OpenAI, reusing the image target options type through explicit separate registration. It has no Audio/LLM dependency. JSON references retain native images/mask and unknown fields; multipart uses ordered image[] uploads, a separate mask and literal text fields. It does not convert between formats, infer capabilities by model name or inject native defaults. The provider snapshots before creating the HTTP client, checks explicit stream conflicts and ambiguous inputs, preserves original current-position file bytes and rejects repeated serialization without closing borrowed streams. It never decodes pixels or repairs masks. Complete JSON is returned only after valid UTF-8, native container/field checks, EOF, declared length and response/client disposal. ImageEditUpstreamException preserves actual status, original bytes and content type for HTTP/native business failures. Variations remain pending. No real OpenAI/image acceptance is claimed.

The same adapter implements optional native JSON/multipart edit SSE through explicit methods. It snapshots before enumeration, binds stream=true only if absent and rejects explicit false. The returned native enumerable executes once, so repeat enumeration cannot send a second upload. Provider-private ImageCountingStream validates original byte lengths without taking source ownership; OpenAiImageEditSse uses strict Infrastructure SSE decoding, retaining full JSON and independent delivery identity. It stores at most the original terminal, with no media aggregation or output-association table. Known indices/counts use exact decimal integer validation without floating-point rounding or allocating by their value. Fewer/no partial images are permitted. Unknown event names do not imply success. Native completion waits for normal EOF and all source/response/client disposal; duplicate/late/truncated/error/control/encoding/cancellation tails cannot first expose success. ImageEditUpstreamException.EditEvent preserves native SSE failure data/target/identity, while ordinary HTTP errors leave it null. Multiple-output streaming semantics and actual image/model/visual quality remain unverified.

Generation now snapshots through the public SDK before enumeration and through the native adapter before HTTP. OpenAiImageGenerationSse owns a separate per-call terminal; it retains native partial/unknown data and holds image_generation.completed until EOF/length and all transport disposal succeeds. Native errors, duplicate/late/malformed/truncated/DONE/encoding/cancellation tails cannot first publish completion. Nonstream generation uses the same strict ImagesResponse container shape while retaining its own exception policy. ImageUpstreamException keeps the old text constructor/ResponseBody and adds copied Body/ContentType plus optional GenerationEvent; byte-body ResponseBody uses explicit strict UTF-8 decoding. Nonstream transport omission/false remains intact and conflicting modes fail. Shared ImageNativeJson, ImageSseData, ImageJsonNumber and ImageResponseBody are private pure protocol helpers inside Image.OpenAI, with no routing, cross-operation state or capability dependencies. Ninety-four independent generation regressions include full fixtures and interleaved generation/edit consumption. Existing generation methods/results and the entry package dependency boundary remain unchanged.

## 6a. Embeddings

`Asgard.Loki.Embedding` is a separate capability referencing only Abstractions. `AddEmbedding(EmbeddingOptions)` validates and snapshots route/target collections at registration. The existing module factory then creates one lazy `EmbeddingClient` per client, with independent per-route selection counters. The entry package, LLM and other capabilities have no new dependency or initialization API.

```mermaid
classDiagram
ILokiClientBuilder --> EmbeddingExtensions : AddEmbedding
EmbeddingExtensions --> EmbeddingConfiguration : validated snapshot
EmbeddingConfiguration --> EmbeddingClient : per-client module
EmbeddingClient --> EmbeddingRouteState : per-route selection
EmbeddingRouteState --> IEmbeddingAdapter : one complete target
IEmbeddingAdapter --> EmbeddingRequest : native Parameters
IEmbeddingAdapter --> EmbeddingResult : native Data and Metadata
EmbeddingResult --> EmbeddingResultMetadata
```

Each borrowed `IEmbeddingAdapter` encapsulates its own server, actual model, credentials and native dialect; it exposes a stable instance `Id` and one `EmbedAsync` operation. Routes match exact public model names. A call snapshots the request parameters, selects one complete target and forwards cancellation; it never retries or fails over. A pre-cancelled call does not consume a target selection. Client disposal does not dispose caller-owned adapters or their dependencies. No conversational Session, cache or cross-capability scheduler is introduced.

`EmbeddingRequest.Model` is a public routing alias. Its extension `Parameters` retain native fields such as OpenAI `input` or Google `content`; core reserves only root `model` and never assumes that different suppliers accept the same input shape. Future provider operations must preserve their own protocol and cannot silently convert those fields. `EmbeddingResult.Data` is an independent native object snapshot; metadata distinguishes public/upstream model and provider identity. Core does not sort vectors, invent indices, tokenize, infer usage, normalize dimensions or decode encodings. Each supplier adapter owns native response validation and provider-specific convenience views. `EmbeddingUpstreamException` retains its original text constructor and adds copied original Body bytes/ContentType with strict opt-in UTF-8 ResponseBody decoding for byte errors. HTTP 200 native errors and binary bodies remain failures without status rewriting or lossy substitution. Core tests use custom in-memory adapters; the separately packaged native OpenAI and Google providers are described below.

Multi-input synchronous requests are distinct from a hosted asynchronous Batch API. Vector databases, similarity search, RAG, chunking, billing, gateway catalogs and background processing are outside this capability. No live embedding acceptance or vector quality has been verified.

### Native OpenAI Embeddings

`Asgard.Loki.Embedding.OpenAI` depends on Embedding, capability-independent Infrastructure and standard HTTP components. Infrastructure supplies only bounded raw HTTP reading, not a cross-capability coordinator. `OpenAiEmbeddingAdapter` encapsulates an explicit API root, actual model, API Key, optional organization/project and named borrowed HTTP factory. It implements one native `POST embeddings` operation, with public-route model mapping as the only mandatory body rewrite. It never injects an encoding default or stream switch, tokenizes, splits inputs or retries. The API Key is constructor-validated and excluded from options JSON.

```mermaid
sequenceDiagram
participant Caller
participant Core as EmbeddingClient
participant Adapter as OpenAiEmbeddingAdapter
participant HTTP as Borrowed IHttpClientFactory
Caller->>Core: Native input/parameters and public model
Core->>Adapter: One selected complete target, request snapshot
Adapter->>Adapter: Snapshot and validate native input/Unicode/request bytes
Adapter->>HTTP: Create named request-local client
HTTP-->>Adapter: One native HTTP response
Adapter->>Adapter: Bounded raw read through Infrastructure, validate actual target
Adapter->>Adapter: Dispose stream/response/client and check cancellation
Adapter->>Adapter: Validate JSON, original indices, count, width and encoding
Adapter-->>Caller: Native Data, metadata and provider-owned views
```

Native input is nonempty text, a text batch, one token array or a token-array batch. Actual token/model limits remain upstream decisions. Complete result validation requires one item per input with unique original indices, uniform nonempty vector widths/encoding and agreement with explicit format/dimensions. Unknown JSON is retained; missing usage is unknown. Float arrays contain finite numbers. Base64 syntax and full float32 byte widths are validated without decoding or assuming an endianness. Malformed/truncated JSON, duplicate JSON properties, broken association, mismatched results, SSE and explicit business errors cannot become a successful empty vector list.

`OpenAiEmbeddingVector` and `EmbeddingResult.OpenAiVectors` are provider-owned native views. They preserve original array order and `Index`; numeric `Values` is an optional copied double view, and `Base64`/explicit `DecodeBytes()` retain original encoded bytes. Raw `Data` is not replaced with a normalized embedding model. The native returned model stays in `Data`, while metadata records configured public/upstream/provider identities. HTTP errors preserve actual status/body; a 200 business error keeps its actual status. Requests/responses and factory-created clients are disposed per call; factory and target adapters remain borrowed. There is no conversational state, hosted Batch/SSE API, vector database or RAG pipeline. Offline final-wire and lifecycle tests do not certify live acceptance or vector quality.

The adapter exposes positive local `MaxRequestBytes` (32 MiB) and `MaxResponseBytes` (64 MiB) policies. Full raw error bytes/content type use the capability's additive exception contract; legacy text projection stays strict UTF-8. Success JSON checks unknown nested strings/member uniqueness as well as vector fields. Target authentication/organization/project never inherit unrelated factory defaults; a supplied actual response request must retain the fixed method/URI. No success precedes normal read, resource disposal and final cancellation. The existing fast rejection of successful SSE remains before body reading.

An explicitly configured canonical M3E text/indexed-numeric profile reuses this same adapter and package with caller-supplied root/model/Key/identity. It adds no vendor reference, model-prefix selection, scalar-to-array coercion, invented indices/model/usage or hosted-service default. Independent scalar/batch fixture cases establish the reusable JSON subset, not live service/model availability or token/Base64/multimodal support.

Cloudflare Workers AI's account-scoped OpenAI-compatible text Embeddings operation also reuses this same adapter/package with a caller-built complete account/proxy API root, actual model, independent Bearer token and client/target identity. The native model is body data, never part of endpoint construction. Seven profile cases verify full scalar/batch wire, root preservation, native indexed numeric output/errors and rejection of the separate ai/run result.shape/data envelope. No native run conversion, invented association, model catalog or Cloudflare gateway/database/hosting capability is implied.

Nine further explicit canonical text Embeddings target profiles reuse the same provider with no production branch/package/API changes: Ark, DashScope compatible, SiliconFlow, Zhipu v4, configured Moonshot-style, OpenRouter-compatible, Xinference-compatible, an existing compatible upstream and an explicitly configured custom target. Twenty-seven scalar/batch/error cases prove the fixed full target, original native request and indexed response subset; target model/Bearer/client are independent and returned model/missing usage stay native. Profile configuration is not brand/hostname/model dispatch, anonymous auth, a general route/auth-template engine, new multimodal/Batch operations or hosted-model availability evidence.

### Jina compatibility and native supplier boundary

The existing OpenAI provider has independent Jina text/dense compatibility fixtures, not a new vendor dependency or branch. Native `embedding_type`/task/late-chunking/normalization/truncation settings pass unchanged through the existing JSON parameter contract; compatible single-vector numeric/float32-sized Base64 output retains actual indices and raw JSON. No OpenAI/Jina option alias is deleted or renamed, no model lookup occurs, and provider authentication remains its own fixed target. Nineteen added offline cases establish this subset and its boundaries; they do not implement a native Jina supplier or verify a model.

Native TextDoc/media/PDF/fused groups do not fit the OpenAI input forms. Native per-token `embeddings`, sparse maps, nullable dimensions and packed/multiple encodings have different output/validation semantics. A binary numeric array may pass generic shape checks if dimensions are omitted; that is not native packing support. Declared bit dimensions must not be silently reinterpreted as numeric-element dimensions. The native `Embedding.Jina` package now implements object/media/fused inputs and dense Float/Base64 single/per-token output independently. Remaining PDF, packed/multiple and sparse formats still need provider-owned association/format validation. Sparse response-schema variants and PDF page counts need stronger contract-specific evidence before claiming native model support. No flattening, fabricated source indices, guessed page expansion, media resolver or implicit asynchronous Batch coordinator is introduced by the compatibility audit.

### Native Google Embeddings

`Asgard.Loki.Embedding.Google` references only Embedding and standard HTTP dependencies. `GoogleEmbeddingOptions` binds a bare actual model ID, API root, Key, named factory and explicit `GoogleEmbeddingOperation` to one target. `EmbedContent` is the default; `BatchEmbedContents` is an explicit synchronous operation, never inferred from Content part count or converted into a hosted batch job. Authentication uses `x-goog-api-key`, not a URI query or another capability's credentials.

```mermaid
sequenceDiagram
participant Caller
participant Core as EmbeddingClient
participant Google as GoogleEmbeddingAdapter
participant Payload as GoogleEmbeddingPayload
Caller->>Core: Public alias and native Google parameters
Core->>Google: Selected complete target
Google->>Payload: Configured native operation and actual resource
Payload->>Payload: Validate Content, batch models and per-item dimensions
Google->>Google: POST models/{actual}:configuredMethod
Google->>Google: Validate envelope, count and per-position dimensions
Google-->>Caller: Native Data plus GoogleEmbeddings view
```

Single bodies retain their native Content/configuration without a root model alias. Batch items missing a model receive the exact target resource; explicit mismatches/nulls are rejected rather than remapped. Both old settings and current `embedContentConfig`, including ProtoJSON aliases and nulls, remain in the supplied envelope. Local dimension checks support exact positive int32 numeric/string/exponent representations without decimal rounding; conflicting declarations/aliases fail. Task/title/media/truncation semantics remain native upstream decisions. No task, budget, dimension, truncation or model default is invented.

Native single/batch response shapes remain separate. Vectors require nonempty finite numerical values; count and each declared dimension match the original request position. Different batch items may request different dimensions, so no uniform-width rule from OpenAI is reused. Numeric ProtoJSON strings retain their original JSON. Google does not provide native input indices here: `GoogleEmbeddingVector` and `EmbeddingResult.GoogleEmbeddings` preserve array order without adding an index. Unknown shape/statistics/usage fields are retained, missing usage stays unknown, and first-party shape-only tensors are not silently converted into public vectors. Metadata records the configured complete target; no conversational Session is introduced.

The adapter rejects invalid/error/duplicate/incomplete JSON and unexpected SSE; the latter is rejected at headers before reading. HTTP/business errors preserve actual status/body. Cancellation, borrowed factory/adapter ownership and per-call request/response disposal follow the Embedding contract. No retries, automatic batch splitting, media upload/download, tokenizer, vector store, RAG or billing are added. Six complete request fixtures and public SDK/lifecycle tests are offline transport evidence, not live media/model acceptance or vector-quality verification. Async batch jobs and Vertex identity are separate operations/providers.

### Native Ollama Embeddings

`Asgard.Loki.Embedding.Ollama` references only Embedding and standard HTTP dependencies. `OllamaEmbeddingOptions` binds a complete native API root, actual model, optional explicit Bearer Key and named borrowed factory. `OllamaEmbeddingAdapter` appends `embed` to the root (default `http://localhost:11434/api/`), preserving tenant prefixes. Model namespace/tag/digest text remains unchanged. A null Key adds no authentication; no environment lookup, login, process launch or model installation is performed.

```mermaid
classDiagram
IEmbeddingAdapter <|.. OllamaEmbeddingAdapter
OllamaEmbeddingAdapter --> OllamaEmbeddingOptions : complete fixed target
OllamaEmbeddingAdapter --> OllamaEmbeddingPayload : native input snapshot
OllamaEmbeddingAdapter --> OllamaEmbeddingResponse : ordered native arrays
OllamaEmbeddingExtensions --> OllamaEmbeddingVector : provider owned view
OllamaEmbeddingExtensions --> EmbeddingResult : complete native JSON
```

The private payload reader snapshots native parameters and counts scalar text, media objects and mixed batches without changing their shape. Current `text`/`image`/`audio` objects retain caller-provided standard Base64 and all original fields; known types/encoding are checked without file decoding or download. Current video inputs are explicitly rejected; unknown fields remain forwarded rather than establishing future acceptance. Missing/null/empty scalar/empty array input expects zero vectors, while each batch empty string remains one input. Only caller-issued requests can exercise that native empty-input behavior; no automatic warm-up or lifecycle coordinator is added.

Positive native integer dimensions require exact returned lengths; zero/negative/null dimensions retain native no-reduction/unset semantics. Nullable `truncate`, `keep_alive` and runtime options keep their native values. The SDK neither parses duration strings nor infers model-specific settings. The response reader validates the required returned model and `embeddings` array, exact input count, nonempty finite vectors, batch dimension consistency and optional nonnegative Int64 durations/token count. It does not inject absent counters, normalize vectors, rewrite a returned canonical model or create OpenAI indices/usage. Provider-owned `OllamaEmbeddingVector` retains the original array and exposes numeric values in native order. Count/order checks cannot establish embedding quality or a server's actual input association.

One complete JSON HTTP call is made; status/body and 200 business errors are preserved. SSE/NDJSON, duplicate properties, truncated/multiple JSON values and inconsistent counts/dimensions fail. Cancellation reaches send/body reads, response resources are disposed and the factory/handler remain borrowed. No LLM, conversion, Session, cache or other capability dependency is introduced. Deprecated native `embeddings` and OpenAI-compatible `v1/embeddings` are distinct contracts with no automatic fallback.

### Native Jina Embeddings

`Asgard.Loki.Embedding.Jina` depends only on Embedding and standard HTTP components. `JinaEmbeddingOptions` fixes the API root, actual model, Key and borrowed named factory. `JinaEmbeddingAdapter` makes one native `POST embeddings`, without OpenAI/Rerank dependencies, model heuristics, field aliases or generation retries. This is separate from the retained OpenAI-compatible text/dense fixtures.

```mermaid
classDiagram
IEmbeddingAdapter <|.. JinaEmbeddingAdapter
JinaEmbeddingAdapter --> JinaEmbeddingOptions : complete target
JinaEmbeddingAdapter --> JinaEmbeddingPayload : native snapshot and explicit settings
JinaEmbeddingPayload --> JinaEmbeddingInput : top level input and fused groups
JinaEmbeddingAdapter --> JinaEmbeddingResponse : original index coverage
JinaEmbeddingResponse --> JinaEmbeddingItemCodec : single or token matrix
JinaEmbeddingItemCodec --> JinaEmbeddingVectorCodec : width and format
JinaEmbeddingExtensions --> JinaEmbeddingItem : provider owned raw view
```

Native text/media objects and ordered batch-only content groups retain their containers and unknown fields. Each top-level item, including a fused group, maps to one indexed result. Groups are neither flattened nor downloaded; empty string, empty batch and zero token matrix remain distinct. Known nullable settings remain null and absent settings stay absent. Explicit multi-vector/token flags enforce their documented dependency, and explicit multi-vector mode cannot combine with nonnull dimensions. Native per-token output without that switch is recognized from its fields rather than a model catalog. The private reader validates known types/text-only late chunking without inferring model-specific maxima or rewriting a foreign OpenAI encoding field.

The response reader requires the native model, usage and indexed data array, with exact count/unique covering indices. Items have one single-vector or matrix field, homogeneous shape/width/encoding across the batch, and token strings matching each matrix's row count. Item token counts may differ. Exact nonnegative token counters are retained, including optional per-modality null fields, without inventing usage or prices. Numeric vectors are finite; Base64 validates complete float32-sized byte groups without interpreting encoded values or endianness. `JinaEmbeddingItem` keeps complete raw JSON, source Index, single/matrix data and optional tokens; copied convenience arrays cannot modify it. Native arrays remain ordered and unpooled.

Known PDF and packed/multiple-encoding requests fail before HTTP until their association/packing contracts are separately implemented. Sparse replies remain unsupported and are not assigned synthetic indices. These are outstanding native formats, not implemented by arbitrary JSON retention. Native status/body and `error`/`detail`/`code` failures, including HTTP 200, are preserved. SSE/NDJSON, duplicate/truncated JSON, bad counts/token links or contradictory output fail without retry. Cancellation reaches send/body reads, responses are disposed and the factory/handler remain borrowed. No Session, LLM, media processing, job coordinator or other capability dependency is introduced.

## 6b. Reranking

`Asgard.Loki.Rerank` is a separate capability referencing only Abstractions. It owns `RerankClient`, `RerankRequest`, `RerankResult`, `RerankResultMetadata`, `RerankOptions`, `RerankRoute`, `IRerankAdapter` and `RerankUpstreamException`. It never references Embedding/LLM, reuses their request/result types or adds business contracts to the unified abstractions.

```mermaid
classDiagram
ILokiClientBuilder --> RerankExtensions : AddRerank
RerankExtensions --> RerankConfiguration : eager validated snapshot
RerankConfiguration --> RerankClient : lazy per-client module
RerankClient --> RerankRouteState : independent selection
RerankRouteState --> IRerankAdapter : one complete native target
IRerankAdapter --> RerankRequest : native Parameters
IRerankAdapter --> RerankResult : native Data and Metadata
RerankResult --> RerankResultMetadata
```

Registration snapshots route/target collections. Each client gets separate per-route round-robin counters over caller-owned adapters. Each adapter encapsulates the complete native server/model/credentials/dialect. A call snapshots native JSON, selects once and forwards cancellation, with no retry/failover or conversational Session. Unknown model aliases, root model overrides and non-JSON Undefined parameters fail before target dispatch. Pre-cancelled calls do not advance selection. Client disposal does not take ownership of borrowed adapters or factories.

The core reserves public routing `Model` and retains all native query/documents/options in `Parameters`. It neither rewrites structured or multimodal documents nor imposes one supplier's top-n/score/index representation on another. Complete native result Data is an independent snapshot; metadata distinguishes public/upstream model and provider ID. Native supplier adapters must validate successful/error responses and original document association, and provide their own convenience views. Core does not compute scores, sort results, fabricate indices, normalize missing values or calculate usage. Raw upstream usage/metadata preservation is not billing logic.

The core contract is verified with custom in-memory adapters. `Asgard.Loki.Rerank.Cohere`, `Asgard.Loki.Rerank.Jina`, `Asgard.Loki.Rerank.Ali` and `Asgard.Loki.Rerank.SiliconFlow` add independent native suppliers. No ranking quality/live provider claim is made. Rerank is a single explicitly requested model operation, not an embedding database, retriever, RAG coordinator, application search endpoint, background service or hosted batch system.

### Native Cohere reranking

`CohereRerankAdapter` implements only `IRerankAdapter` and references only Rerank plus standard HTTP dependencies. Its immutable target options bind service root, actual model, API Key, explicit `CohereRerankApiVersion.V1` or `V2`, optional client header and named borrowed HTTP factory. A fixed version selects `v1/rerank` or `v2/rerank`; the adapter never infers a version from input shape or switches it after a failure.

```mermaid
classDiagram
CohereRerankAdapter ..|> IRerankAdapter
CohereRerankAdapter --> CohereRerankOptions
CohereRerankOptions --> CohereRerankApiVersion
CohereRerankAdapter ..> RerankResult
CohereRerankExtensions ..> RerankResult
CohereRerankExtensions ..> CohereRerankItem
```

v1 string/document inputs, rank-fields order and returned-document intent stay native. v2 accepts string inputs, including caller-authored YAML, and keeps native token/priority settings. Unknown fields, omitted/false/null values and exact JSON numbers are not filtered or migrated. Only the public root model is replaced. Snapshots exist before HTTP awaits, including direct adapter calls. The adapter never changes top-n, injects version defaults, converts objects to text/YAML, tokenizes, truncates or splits requests.

Native JSON results retain complete order and metadata. The adapter checks the requested result count, unique original input indices and finite unit-interval scores without sorting or normalizing. v1 returned document text and every original object field must match the indexed input exactly; explicitly requested documents must be present. Provider-owned `CohereRankings`/`CohereRerankItem` expose raw data and convenience fields without adding a shared ranking schema to the core. Views constructed without a request cannot certify request association. `double` views do not replace original JSON number precision.

HTTP and successful-envelope errors propagate with native status/body. Non-JSON, duplicates, truncated JSON, invalid associations or successful SSE fail explicitly; SSE is rejected before body reading. Each call owns its HTTP request/client/response, while factories and adapters remain borrowed. Cancellation before dispatch, during send/body reads and after body aggregation cannot become a successful result. No retry, fallback, score-quality claim, billing operation or live Cohere verification is introduced. See the [supplier support matrix](../src/Asgard.Loki.Rerank.Cohere/README.md).

### Native Jina reranking

`JinaRerankAdapter` implements only `IRerankAdapter`; its package references only Rerank and standard HTTP dependencies. Complete target options hold actual model, versioned base address, credential and named borrowed HTTP factory. The model string is sent unchanged, with no local model-name catalog, automatic modality selection or fallback. Jina owns the acceptance of each model's native text/multimodal/listwise request form.

```mermaid
classDiagram
JinaRerankAdapter ..|> IRerankAdapter
JinaRerankAdapter --> JinaRerankOptions
JinaRerankAdapter ..> RerankResult
JinaRerankExtensions ..> RerankResult
JinaRerankExtensions ..> JinaRerankItem
```

Queries retain native strings or ImageDoc objects; documents retain string/TextDoc/ImageDoc arrays, media references and extension fields. The SDK does not fetch images, convert objects, guess MIME, trim text or add native defaults. Known `text`/`image` ambiguity is rejected explicitly. Nullable options remain distinct from omission/false. Exact integer validation preserves native numeric JSON and does not cap top-n or raw token counters at Int32. Current max-doc-length validation follows the native 1–8192 bound; upstream model acceptance remains separate.

Successful JSON must contain native model, usage and complete ranked results. Original indices must be unique and belong to the dispatched candidates; document content must match its indexed original text/image. A returned bare string keeps its native container and can be matched through the original index; an explicitly typed object cannot silently change modality. Unknown input metadata has no promised upstream echo. Required documents follow the native omitted-option default or explicit true; null is not reinterpreted as true. Explicit returned embeddings must exist for every ranked item and stay attached to its index. No shared Embedding contract, vector computation or normalization is added.

Jina scores require finite numbers without importing Cohere's unit-interval rule. Full raw numbers, usage, item/media/embedding containers and future fields remain unchanged in `Data`; convenience vectors are copied. Without a request, provider-owned views can validate native shape but cannot certify original-document identity or the expected result count. HTTP status/native error bodies, strict JSON/truncation/duplicate handling, header-stage SSE refusal, cancellation and borrowed ownership follow the independent supplier pattern. No retry/failover, live model or quality claim is added. See the [Jina supplier guide](../src/Asgard.Loki.Rerank.Jina/README.md).

### Native DashScope reranking

`Asgard.Loki.Rerank.Ali` references only Rerank and standard HTTP components. `AliRerankOptions` explicitly binds the native API root (workspace/region), actual model, Key and named borrowed factory. `AliRerankAdapter` appends `services/rerank/text-rerank/text-rerank` and performs one complete JSON call, preserving any root prefix. No model-name routing, region inference, Key borrowing or fallback is introduced.

```mermaid
classDiagram
IRerankAdapter <|.. AliRerankAdapter
AliRerankAdapter --> AliRerankOptions : explicit complete target
AliRerankAdapter --> AliRerankPayload : native input and parameters
AliRerankPayload --> AliRerankDocument : source identity snapshot
AliRerankAdapter --> AliRerankResponse : nested output and source indices
AliRerankExtensions --> AliRerankItem : provider owned view
AliRerankExtensions --> RerankResult : unchanged native JSON
```

The private payload reader snapshots native nested `input.query`/`input.documents` and `parameters`; it does not flatten the DashScope HTTP contract into another supplier's shape. Query strings or native text/image objects and text/image/video document arrays retain their original containers, order, Unicode and unknown fields. The provider validates a nonempty supported container, positive integer `top_n`, boolean return flag, string instructions and exact unit-interval `fps`; it never injects default limits/return flags or guesses model-specific media/token limits. Unknown fields are forwarded rather than certified. No Image/Video dependency, SDK media download or format interpretation is required to transmit caller-owned native references.

The private response reader validates native `request_id`, `output.results` and exact nonnegative `usage.total_tokens`, plus `prompt_tokens` when present. Results must match the input/top-n count and retain unique in-range original indices. Returned documents are validated even without a return request; explicit `return_documents=true` requires them. Text wrappers match exact indexed source content, including native text wrappers echoing a media reference; explicit media modality/value must agree with that source. This validates protocol identity without proving server media interpretation. Scores retain original JSON and exact `[0,1]` validation without recalibration or resorting. `AliRerankItem` exposes original Index/score/document and independent raw item JSON; no universal result, invented model or generic usage wrapper is added.

Native code/message/error failures remain errors even with HTTP 200 and apparent results. Original status/body are retained; malformed/truncated/duplicate JSON and SSE/NDJSON fail. Cancellation reaches send/body reads; responses are released and borrowed factory/handler ownership remains with the caller. Entry/abstraction, LLM, Embedding, other suppliers and conversational state are unchanged.

### Native SiliconFlow reranking

`Rerank.SiliconFlow` references only Rerank and standard HTTP dependencies. Its fixed options bind versioned API root, actual model, API Key and named borrowed HTTP factory. It appends `rerank` without model-name routing, Key borrowing or protocol fallback. The native operation uses neither LLM Session state nor Embedding/Image dependencies.

```mermaid
classDiagram
IRerankAdapter <|.. SiliconFlowRerankAdapter
SiliconFlowRerankAdapter --> SiliconFlowRerankOptions : complete fixed target
SiliconFlowRerankAdapter --> SiliconFlowRerankPayload : unchanged scalar or array wire shape
SiliconFlowRerankPayload --> SiliconFlowRerankDocument : indexed private snapshot
SiliconFlowRerankAdapter --> SiliconFlowRerankResponse : native id and results
SiliconFlowRerankExtensions --> SiliconFlowRerankItem : provider owned view
SiliconFlowRerankExtensions --> RerankResult : unchanged native JSON
```

Query strings/ImageDoc and scalar or array document inputs retain their native containers, order, text/media references and extensions. Known option types and exact integer/overlap bounds are validated without injected defaults, local chunking, MIME guessing or model catalogs. A private singleton array supports index-zero association for a scalar input, while the wire scalar stays unchanged. Complete result counts, unique original indices and returned value/modality links are checked against the immutable request snapshot, including optional returns. Scores remain finite native numbers without cross-supplier calibration; required documents cannot disappear.

The supplier validates native `id/results` rather than inventing Jina model/usage fields or inheriting Cohere's array/version rules. Optional current `meta.tokens` and older `tokens` envelopes retain their raw forms; known counters are exact nonnegative integers, missing values remain unknown and billing metadata is passive raw JSON. Standalone views own snapshots but cannot prove original-request identity. Video is not asserted from an intro alone when the current concrete schema defines only text/image objects.

Success requires complete strict UTF-8 JSON, valid native/business status and normal response/client disposal. Header-stage non-JSON success rejection, body/tail/disposal failure and cancellation through final disposal prevent successful return. Borrowed factories/handlers are never disposed. No source download, media decoder, score-quality/live-account claim, RAG pipeline or billing implementation is added. See the [supplier guide](../src/Asgard.Loki.Rerank.SiliconFlow/README.md).

### Vertex MaaS explicit Chat provider

`GoogleVertexMaaSLlmProvider` adds native Chat JSON/SSE within the existing supplier package. The target base includes the complete project/location `endpoints/openapi` resource and its actual model is the exact `publisher/model` body selector. Authentication borrows the existing supplier token-source/token contracts. No core protocol, credential fingerprint, standard/Express provider identity or package dependency changes.

```mermaid
classDiagram
IChatCompletionsAdapter <|.. GoogleVertexMaaSLlmProvider
ILlmCredentialSupport <|.. GoogleVertexMaaSLlmProvider
GoogleVertexMaaSLlmProvider --> GoogleVertexMaaSLlmOptions : snapshots policy
GoogleVertexMaaSLlmProvider --> IGoogleVertexLlmTokenSource : borrows
GoogleVertexMaaSLlmProvider --> IHttpClientFactory : borrows
GoogleVertexMaaSLlmProvider ..> VertexJson : private bounded strict JSON
GoogleVertexMaaSLlmProvider ..> VertexMaaSStreamState : private choice and tool association
GoogleVertexMaaSLlmProvider ..> VertexReadStream : bounded raw SSE bytes
```

MaaS has a separate explicit provider/Session identity. Stable principal/source and complete endpoint/model/policy bind a Session; refreshed short-lived tokens do not. The request only replaces routed model and method stream, retaining raw history, tools/IDs, reasoning/schema and unknown native data. HTTP/root errors remain native; EOF, lengths, strict encoding, disposal and final cancellation precede success. It does not infer suppliers from suffixes, acquire cloud credentials, retry/fail over, manage projects or execute tools.

SSE retains original choice/tool indices, IDs, name/argument fragments, reasoning, usage and unknown event metadata without aggregation or rewriting. The private state bounds association counts, validates exact numeric indices, stable IDs and native choice finishes, and rejects repeated/reopened/missing or mismatched state. Every event from the first finish onward waits for native DONE, EOF/length and complete disposal before delivery; no successful terminal escapes late errors or cancellation. A bounded pending tail avoids unbounded terminal buffering; raw-byte bounds apply before line parsing. Unknown native finish reasons remain native. The SSE semantics change the MaaS binding domain, requiring fresh Sessions for its JSON-only predecessor. Sixty-two additional cases bring Vertex coverage to 451; real cloud identity/model acceptance remains unverified. See the [MaaS initialization and limits](../src/Asgard.Loki.LLM.GoogleVertex/README.md#explicit-maas-chat-jsonsse).

### AWS Bedrock native Claude provider

`Asgard.Loki.LLM.AWS` references the LLM capability, Infrastructure and standard HTTP. Its `AwsLlmProvider` implements the existing ClaudeMessages adapter for InvokeModel JSON and native binary InvokeModelWithResponseStream; it does not reference another supplier or Conversion. The Runtime root/proxy and actual model ID/profile/ARN are explicit target fields. Region, body version, byte policy, named client and independently snapshotted native request headers are explicit provider configuration.

```mermaid
classDiagram
IClaudeMessagesAdapter <|.. AwsLlmProvider
ILlmCredentialSupport <|.. AwsLlmProvider
AwsLlmProvider --> AwsLlmOptions : snapshots
AwsLlmProvider --> IAwsLlmCredentialSource : borrows
IAwsLlmCredentialSource --> AwsLlmSigningCredentials : immutable principal and expiry assertion
AwsLlmProvider --> IHttpClientFactory : borrows
AwsLlmProvider ..> AwsSigV4 : private HMAC signing
AwsLlmProvider ..> AwsJson : private strict bounded JSON
AwsLlmProvider ..> AwsEventStreamReader : bounded CRC and typed headers
AwsLlmProvider ..> AwsClaudeStreamState : private native block lifecycle
AwsEventStreamExtensions --> AwsEventStreamFrame : immutable supplier frame view
```

The existing External principal contract binds stable source/role identity and complete target/configuration; refreshed access keys/tokens do not invalidate Sessions. Credentials are acquired once, with assertion/source/expiry checks and another check immediately before signing/sending. Signing uses the actual host/body/native headers, optional Session Token, explicit region and service bedrock. Model slashes stay within an escaped path parameter; canonical non-S3 SigV4 double encoding is independent of wire escaping. Default authentication/request settings cannot inject an unselected token or native control. Derived signing keys are cleared, not cached. No cloud login, default credential discovery, role assumption, clock-skew retry or model failover is implemented.

Only routed model/stream and selected anthropic_version change in the body; native tool/results IDs, reasoning/signatures, schemas/cache/usage and unknown values remain raw. Strict encoding/duplicate JSON, exact raw lengths, EOF/disposal and final cancellation guard success; native errors preserve status/body. Native Nova InvokeModel and Mantle remain separate pending operations; native Runtime Bearer is documented below; Converse JSON/EventStream is documented below, not inferred from a model name. No real AWS identity or model acceptance is claimed. See the [supplier initialization and limits](../src/Asgard.Loki.LLM.AWS/README.md).

Native binary framing validates lengths/prelude CRC/message CRC before publication. Exact typed headers and raw outer payload/wire remain in an immutable AWS-owned frame view attached weakly to original native events or frame-specific exceptions; the core result API is unchanged. Claude JSON is decoded only from chunk bytes without injected fields. Unknown outer JSON and native metadata remain in order; unknown binary payloads fail explicitly with raw frames available. Block/tool association and native terminal state stay provider-local, with finite frame/header/block/tail policies and raw total bytes. First finish/failure plus all tails wait for complete source EOF/length/disposal and final cancellation; no native success escapes late errors. A new AWS binding domain requires fresh JSON-only predecessor Sessions. At the EventStream contract, 97 additional cases brought AWS coverage to 188 and total offline coverage to 5311; the 28-package dependency graph is unchanged. Native frame extensions are scoped to original events/exceptions, not newly constructed cross-protocol events. No task hosting, shared business coordinator or cloud identity discovery is added.

### Native Bedrock Converse contracts and JSON/EventStream

The LLM capability owns a distinct `BedrockConverse` protocol flag (64), native request/response/event contracts, client and adapter interface. The entry package still depends only on Abstractions; the capability references no AWS SDK or vendor package. The existing AWS supplier implements `IBedrockConverseAdapter` alongside Claude, reusing only its private HTTP/signing/source layer. API selection is explicit, never inferred from model names. ConverseStream uses an independent supplier-local lifecycle; cross-protocol mapping remains a separate pending milestone.

```mermaid
classDiagram
LlmClient --> IBedrockConverseClient
IBedrockConverseClient <|.. BedrockConverseClient
BedrockConverseClient --> BedrockConverseRequest
BedrockConverseClient --> BedrockConverseResponse
BedrockConverseClient --> BedrockConverseEvent
BedrockConverseClient ..> LlmInvocation : existing complete target binding
IBedrockConverseAdapter <|.. AwsLlmProvider
AwsLlmProvider ..> BedrockConverseResponse : unchanged native JSON
AwsLlmProvider ..> BedrockConverseEvent : direct native frame JSON
AwsLlmProvider ..> AwsConverseStreamState : independent bounded block and terminal state
AwsLlmProvider ..> AwsEventStreamReader : shared private binary framing only
LlmJsonEvent <|-- BedrockConverseEvent : Type uses EventName
AwsEventStreamExtensions --> AwsEventStreamFrame : original native event or exception
```

The DTO exposes only logical Model plus native JSON extension Parameters so messages may remain absent or explicitly null. Core snapshots before Session waits, changes only its routed model, checks explicit adapter/protocol registration and final cancellation, and synthesizes no stream or provider settings. The provider moves the actual model ID/profile/ARN to the converse URI, removes only SDK model and retains all native body fields. Unlike Claude, it does not remove explicit unknown stream fields or inject/check anthropic_version; unknown response type fields do not acquire Claude event semantics. Result output/stopReason/usage/metrics/trace/extra fields remain native. Source, region, identity, byte/JSON/length/EOF/disposal/error boundaries are the existing AWS private transport contract.

Existing protocol numbers, fingerprint algorithms and AWS default binding bytes remain unchanged. A Session still cannot switch protocol; changing declared target flags invalidates its fingerprint as usual. ConverseStream adds 71 AWS cases and one core event-type case, bringing totals at that contract to 5435 (300 AWS; 179 core), still 28 packages. The stream uses the explicit converse-stream URI/Accept and unchanged Converse body without Claude headers/Base64. Native event names remain authoritative through the base event Type view; payload type/error/bytes extensions remain raw. Private Converse state permits implicit text/reasoning starts and validates explicit tool/result/image starts, exact indices and native closure. messageStop and all tails wait for metadata usage/metrics, EOF/length/disposal and final cancellation. Unknown fields/events and image-delta errors remain native; transport/service errors preserve status, payload and valid raw frames. No aggregation, synthetic completion or tool/history execution is introduced. The optional nullable MaximumTrackedConverseBlocks policy defaults effectively to 128; default omission preserves exact preceding AWS identity bytes, while an explicit value invalidates old bindings normally. JSON/stream token rotation and complete-target recovery remain stable.

No universal message shape, capability coordination layer, model catalog, tool/media execution or application service is introduced. Real Converse/Nova acceptance is unverified; see the [native supplier guide](../src/Asgard.Loki.LLM.AWS/README.md#explicit-native-converse-json).

### Explicit AWS Runtime API Key mode

The additive AwsLlmProvider constructor without IAwsLlmCredentialSource selects native Runtime API Key/Bearer; the existing source-taking signature still selects External/SigV4. A private immutable mode selects the single supported LlmCredentialKind and a separate non-secret binding domain. No public universal credential service, new protocol flag or dependency is introduced. Options/headers are still snapshotted; required region participates in configuration binding without rewriting the explicit target root/model.

```mermaid
classDiagram
LlmOptions --> AwsLlmProvider : explicit constructor selection
AwsLlmProvider --> LlmCredentialKind : External for source ctor or ApiKey for source-free ctor
AwsLlmProvider --> IAwsLlmCredentialSource : borrows only for SigV4
AwsLlmProvider ..> AwsSigV4 : SigV4 only
AwsLlmProvider --> IHttpClientFactory : borrowed in both modes
AwsLlmProvider ..> AwsEventStreamReader : same private framing
AwsLlmProvider ..> AwsClaudeStreamState : same native Claude lifecycle
AwsLlmProvider ..> AwsConverseStreamState : same independent Converse lifecycle
```

Bearer mode sends one opaque selected Authorization value and actual Host, emits no signing/date/hash/token headers and rejects unselected authentication/native-control defaults. It never reads an environment/profile or invokes a signing source, discovers principals, issues/refreshes keys or retries/falls back. Existing native body/version policies and JSON/binary bounds/CRC/identity/terminal/disposal/cancellation remain shared without a business coordinator. The opaque key follows existing core API-Key fingerprints: changes require a new binding, while unchanged configuration supports cross-client/JSON/stream fixed-target recovery. Exact old SigV4 default identity bytes, core credential algorithms and conversion-v25 stay unchanged.

Eight authored HTTP manifests and existing full native/signature/binary/frame fixtures cover all four methods and actual models/ARNs through direct/public paths, default isolation, snapshots, secret-free bindings, key/config/auth changes, recovery and late native/transport failures. Separate public common-text conversion tests prove authentication delegation without a production Conversion reference. Runtime compatible Messages/Chat/Responses variants, Mantle, native Nova InvokeModel and real authentication/model acceptance remain pending. See the [supplier initialization](../src/Asgard.Loki.LLM.AWS/README.md#explicit-bedrock-runtime-api-key-authentication).

### OpenAI HTTP boundary and binding migration

`LLM.OpenAI` retains its existing constructor signatures and adds immutable `OpenAiHttpOptions` (32 MiB raw body, 128 buffered terminal/tail events by default) and a combined HTTP/WebSocket overload. Only supplier-local JSON/byte/terminal helpers and the shared Infrastructure SSE parser are used. There is no provider-to-provider reference or new capability/business coordinator.

```mermaid
classDiagram
    OpenAiLlmProvider --> OpenAiHttpOptions : snapshots limits
    OpenAiLlmProvider --> IHttpClientFactory : borrows
    OpenAiLlmProvider --> OpenAiHttpJson : strict JSON and complete bytes
    OpenAiLlmProvider --> OpenAiHttpReadStream : bounded raw SSE bytes
    OpenAiLlmProvider --> OpenAiHttpStreamState : native HTTP terminal state
    OpenAiLlmProvider --> SseReader : references Infrastructure parser
```

Complete results and terminal candidates are published after real EOF, declared-length checks, owned response/client disposal and final cancellation. DONE is not an early return; append/truncation/late failures invalidate held success. Initial deltas remain incremental. Responses known lifecycle IDs/status/terminal closure are checked; Chat keeps original sparse choices/tools and requires native DONE or error. The adapter does not aggregate arguments, execute tools or certify every choice/tool schema. Unknown native objects/events remain raw. Error/incomplete states are preserved rather than converted into successful completion.

`openai-http-v2` includes HTTP limits and named client in supplier identity. All predecessor OpenAI Sessions (including its WebSocket bindings) need new IDs/expiry; core fingerprint algorithms, other supplier identities and conversion-v25 remain unchanged. Sixty-four new offline cases bring this supplier to 275 and total coverage to 5681, with 28 packages. Full native HTTP/JSON/SSE manifests and public SDK snapshots test reasoning/schema transmission, tools/IDs, precision, unknown fields, cancellation and resource failures. Native cloud-compatible endpoint coverage and live model behavior are separate pending evidence.

### HTTP Responses ownership boundaries

The existing core HTTP Responses client records ownership only for explicitly known created/in-progress/queued/completed/failed/incomplete lifecycle events. It uses the existing native event `Type` contract (JSON type, otherwise SSE name). Unknown event bodies, including business `response.id` and `error` members, remain raw rather than affecting Session response ownership. No new public type, provider dependency, fingerprint algorithm or coordinator is added. Complete-result and existing WebSocket registration remain unchanged; the SDK does not purge previous cached entries. Nine public SDK regressions cover raw delivery, valid lifecycle registration before publication, empty unknown IDs and pre-HTTP continuation rejection.

### Anthropic native HTTP and explicit authentication

`LLM.Anthropic` keeps the original constructor signature and adds immutable `AnthropicHttpOptions` plus `AnthropicAuthentication`. Authentication is an explicit Key/Bearer choice consuming the existing core API Key credential kind. It does not acquire cloud identities, parse gateway credentials or infer the mode from host/model. Version, named client, auth and limits bind under the new `anthropic-http-v2` domain; predecessor Sessions need new IDs/expiry. Other native identities and core/conversion-v25 algorithms are unchanged.

```mermaid
classDiagram
    AnthropicLlmProvider --> AnthropicHttpOptions : snapshots
    AnthropicLlmProvider --> AnthropicMessagesContract : validates version and request mode
    AnthropicHttpOptions --> AnthropicAuthentication : explicit header
    AnthropicLlmProvider --> IHttpClientFactory : borrows
    AnthropicLlmProvider --> AnthropicHttpJson : bounded strict bytes and JSON
    AnthropicLlmProvider --> AnthropicHttpReadStream : raw SSE bounds
    AnthropicLlmProvider --> AnthropicStreamState : own block and terminal lifecycle
    AnthropicLlmProvider --> SseReader : shared Infrastructure parser
```

The supplier now owns its complete HTTP boundary rather than the old generic native HTTP helper. Source message/content/tool association uses finite supplier-local state; unknown data remains raw and indices/IDs are not renumbered. No argument aggregation, image/document interpretation, reasoning/signature rewriting or tool execution is introduced. Stop-reason candidates and native terminal/tail events wait for EOF/length, async/sync disposal and final cancellation; late errors discard held success. Strict bytes/JSON and policy limits fail without trimming or retrying. A named client's selected auth/version/Host is overridden per request, while unselected auth/signature defaults fail without send.

The Anthropic package handles API-Key and Bearer Messages endpoints. The AWS package owns InvokeModel, Converse and Mantle SigV4. For the `2026-10-21` Messages contract, Bedrock Runtime InvokeModel and Vertex rawPredict carry `anthropic_version` in the JSON body. Mantle carries `anthropic-version` in the signed HTTP headers. The configured version participates in the corresponding provider binding. See the [AWS provider](../src/Asgard.Loki.LLM.AWS/README.md) and [Vertex provider](../src/Asgard.Loki.LLM.GoogleVertex/README.md).

### Native Messages settings and sample integrity

The `apiVersion` constructor argument selects the Messages wire contract and participates in Session identity. Its default is `2023-06-01`. Selecting `2026-10-21` checks removed sampling fields and role-specific document and citation rules before HTTP. Both versions use the Messages endpoint. A synchronous `max_tokens: 0` request can pre-warm the prompt cache on supported targets. Cross-protocol conversion rejects cache pre-warming. See the [supplier contract](../src/Asgard.Loki.LLM.Anthropic/README.md).

The separate conversion test composition fixes the existing decorator to ClaudeMessages and the existing Anthropic transport, keeping production dependencies unchanged. Sixteen new public SDK tests compare independent complete final requests for high/off thinking and Schema constraints under explicit Key/Bearer modes. Schema naming loss still requires explicit consent and a diagnostic; budgets cannot override an off source, and late native errors cannot release converted finish. No algorithm/option/contract change is introduced. Full native fixtures align block indices with final array positions; an extra raw sparse-index passthrough test is kept separate from two strict conversion rejection cases.

### Explicit Mantle SigV4 native Messages

`LLM.AWS` adds `AwsMantleLlmProvider` and `AwsMantleLlmOptions` inside the existing supplier package. The provider implements the existing Claude adapter and External-credential declaration; it does not advertise Converse, Chat, Responses or other operations. It borrows the existing AWS source/factory and reuses only AWS-private JSON/signing/Claude association helpers. SSE transport parsing comes from the capability-independent Infrastructure package. There is no reference to Anthropic/Conversion/another capability and no common cross-capability coordinator.

```mermaid
classDiagram
    IClaudeMessagesAdapter <|.. AwsMantleLlmProvider
    AwsMantleLlmProvider --> AwsMantleLlmOptions : snapshots
    AwsMantleLlmProvider --> IAwsLlmCredentialSource : borrows stable principal source
    AwsMantleLlmProvider --> IHttpClientFactory : borrows
    AwsMantleLlmProvider --> AwsSigV4 : service bedrock-mantle
    AwsLlmProvider --> AwsSigV4 : service bedrock unchanged
    AwsMantleLlmProvider --> AwsClaudeStreamState : native block and terminal association
    AwsMantleLlmProvider --> AwsSseReadStream : bounded raw SSE
    AwsMantleLlmProvider --> SseReader : shared Infrastructure parser
```

Mantle selects a native `/messages` operation under the explicitly supplied prefix, keeps model in the body and fixes only actual model/method stream. Version is an explicit header, not an injected InvokeModel body field. Unknown fields and tool/reasoning/signature/encrypted content remain native. Optional selected native headers are snapshotted/signed/bound; unselected auth/signing/native defaults cannot leak into a complete target. Source/principal/expiry checks bracket acquisition and client creation; there is one signed call without retry, target switch, identity discovery or resource management.

JSON/SSE reads validate raw limits, encoding, duplicate JSON and declared lengths. Claude association stays finite; native terminal candidates/tails wait for real EOF, async/sync disposal and final cancellation, while initial deltas remain incremental. Late native errors retain status/body and invalidate held success. Native SSE does not expose a fabricated AWS EventStream binary frame. New `aws-mantle-messages-sigv4-v1` identity binds fixed service, region/version/header/policy/client/source; temporary key/token rotation for the same source/principal remains stable. Runtime/AWS identities and exact default signatures, core fingerprint algorithms and conversion-v25 are unchanged.

Four independent native resources and sixteen Python signature vectors cover final byte order, encoded roots/ports, complete/stream, direct/public paths and temporary credentials.

### Native Nova Invoke JSON and separate core protocol

The LLM capability adds `BedrockNova` (128), `IBedrockNovaClient`/`IBedrockNovaAdapter`, native request/response/event types and `.LLM.BedrockNova`. Existing protocol numbers/default flags remain unchanged. The request reserves only model and preserves all other raw JSON before Session waits; core routing writes only the selected actual model. Nova event envelopes retain a decoded native type separately from original outer event name; root business type fields do not select a lifecycle. Core depends on no supplier; entry still depends only on Abstractions.

```mermaid
classDiagram
    LlmClient --> IBedrockNovaClient : BedrockNova
    IBedrockNovaClient <|.. BedrockNovaClient
    BedrockNovaClient --> LlmInvocation : complete target and Session
    BedrockNovaClient --> IBedrockNovaAdapter : fixed explicit protocol
    IBedrockNovaAdapter <|.. AwsLlmProvider
    AwsLlmProvider --> AwsSigV4 : existing bedrock service
    AwsLlmProvider --> AwsJson : native complete bytes
```

The existing AWS provider shares its own Runtime authentication/HTTP preparation, with an explicit Nova operation branch instead of model-name dispatch. It removes only the SDK model, uses the same single escaped InvokeModel path segment and keeps native schemaVersion/settings/media/tool/opaque fields. Claude version/stream stripping is not applied to Nova. Complete Nova JSON retains all original content and stop/usage/metrics. Nova awaits async source disposal as well as normal EOF/length, owned response/client release and final cancellation. Source/factory ownership and generation no-retry rules remain unchanged.

Nova binary streaming is explicitly unsupported before acquisition/HTTP at this JSON contract; core stream contracts are tested using an application-owned adapter. No fake stream, nonstream fallback or automatic Converse conversion is added. Converter matrix remains four protocols, with two new strict/allow-loss rejection cases. No options are added to existing AWS configuration, so prior Runtime/Mantle/Key binding bytes and signatures remain unchanged. Protocol flags and Session protocol participate in normal complete-target validation.

Fixtures prove wire fidelity and native resource/error boundaries, not real account/model/media acceptance. Stream decoding/lifecycle and explicit Nova/Converse mapping remain pending.

### Native Nova binary Invoke streaming

The existing AWS supplier implements `NovaStreamAsync` and the existing native adapter stream method. It keeps the JSON preparation/authentication path with explicit stream operation/Accept; there is no public core protocol/interface expansion in this contract. The supplier-private decoder consumes CRC-checked binary frames, parses `chunk.bytes` as a complete native envelope and uses a separate finite `AwsNovaStreamState` for known message/content/ordinary tool/metadata closure. Confirmed fields are checked without borrowing Converse-only media/result/signature constraints or aggregating content/arguments. Unknown data remains original.

```mermaid
classDiagram
    AwsLlmProvider --> AwsEventStreamReader : raw lengths CRC and typed headers
    AwsLlmProvider --> AwsNovaStreamState : separate native envelope lifecycle
    AwsLlmProvider --> BedrockNovaEvent : complete envelope and decoded native Type
    BedrockNovaEvent --> AwsEventStreamExtensions : weak original-frame attachment
```

Event Data is the full inner JSON, EventName the original outer name, Type the recognized inner native name or raw outer name. Valid original frame/header/Base64-wrapper bytes remain in AWS-owned views; no transport fields are injected into native JSON or imported into core. Non-JSON binary data fails with its valid raw frame available. Stop/usage/tails wait for normal EOF, lengths, async/sync response/client disposal and final cancellation, while initial events remain incremental. Metadata requires native usage; metrics is optional but validated when present. Original errors and all malformed/corrupt/late tails fail without synthetic success, reconnect or resend.

`MaximumTrackedNovaBlocks` is a nullable AWS-owned policy with effective default 128. Default omission preserves preceding Runtime/Key binding bytes and exact signatures; explicit values enter the existing full-target identity. Other frame/header/raw/tail policies and stable principal/source rotation remain supplier-local. Core/other supplier identities, dependency direction and conversion-v25 remain unchanged.

## 7. HTTP and errors

Providers own address/authentication/protocol mapping. API roots include their version path. Do not hard-code model lists or rewrite model suffixes heuristically.

The library itself never retries or hedges generation requests. Named HTTP clients must also disable automatic unsafe-method retries/hedging. The caller configures timeouts and optional standard resilience components through the supplied factory.

HTTP failures preserve status and original body in capability-specific exceptions. Streaming protocol failures remain complete protocol events where applicable. End-of-stream without the required terminal event is an interruption, not success. SSE parsing respects event boundaries, multiline data and arbitrary UTF-8/network fragmentation.

## 8. Tests, packaging and documentation

- Use xUnit v3 with Microsoft.Testing.Platform. Honor the test framework's cancellation token.
- Use `MemoryDistributedCache`, a test coordinator and local HTTP handlers. Unit tests need no provider key, network, external Redis or wall-clock waits.
- Test whole-target identity, concurrent first binding, cross-client continuation, configuration changes, foreign response IDs and unknown data preservation.
- Verify audio byte order/completion and OpenAI image payloads, partial/final events, URLs and Base64 results.
- Live provider calls, account permissions and Redis cross-process coordination are separate integration checks; never describe stubbed protocol tests as live verification.
- Verify final wire payloads through the public LLM client for both protocols and stream modes. Native tools, strict schemas, reasoning fields and opaque items follow each protocol's own shape; do not infer Chat-to-Responses conversion. The [parameter verification record](llm-parameter-verification.md) distinguishes transmission checks, actual model behavior and known upstream failures. Preserve strict failing assertions when the upstream ignores a correctly sent parameter.
- The live-test contract is defined in [testing.md](testing.md), with `.env.example` as a credential-free template. The current Volcengine LLM suite uses four variables: explicit live opt-in, API Key, Chat model and Responses model. Address, parameters, budgets and timeouts live in test code. `eng/Test-Live.ps1` invokes the separate integration project, which is excluded from the ordinary solution and test discovery. Ordinary tests and automatic CI remain offline. These variables are test-fixture configuration, not a library initialization API.
- Pack each library independently. Inspect actual nuspec dependencies to prevent capability/provider leakage. Building or packing does not authorize publishing.
- English README is primary; translations are auxiliary. Every provider README states supported APIs, initialization, limitations and verification status. Unsupported features must remain explicit.

## 9. Protocol references

- [OpenAI Responses streaming](https://developers.openai.com/api/docs/guides/streaming-responses)
- [OpenAI image generation](https://developers.openai.com/api/docs/guides/image-generation)
- [Ark quick start](https://docs.volcengine.com/docs/ark/quick-start?lang=en)
- [Volcengine V3 HTTP TTS](https://www.volcengine.com/docs/6561/1598757?lang=zh)

## Typed conversion source error discrimination

The private `SourceStream` keeps typed native error discrimination separate from conversion field-loss policy. Claude Messages recognizes its `error` type; Responses additionally recognizes its `response.failed` type. Untyped root error guards remain defensive failures. Known non-error event extensions and unknown typed events pass through the existing loss classifier, so strict conversion rejects unsupported data while explicit loss consent can convert the known subset with cumulative diagnostics. Function arguments and business objects are not recursively scanned as transport errors. Native copies and native provider state remain separate.

```mermaid
sequenceDiagram
    participant Native as Native adapter
    participant Source as Conversion SourceStream
    participant Policy as Loss policy
    participant Target as Target stream
    Native->>Source: Whole typed JSON event
    alt Native protocol error type
        Source-->>Native: Fail without converted success
    else Known event or unknown extension
        Source->>Policy: Known content and loss diagnostics
        Policy->>Target: Accept only permitted representation
    end
    Native->>Source: Normal enumeration and disposal completed
    Source->>Target: Validate source state and then complete
```

Metadata-only unknown events may emit no converted result. When a source event emits target deltas, their independently copied original JSON stays available; diagnostics accumulate without claiming every skipped frame is retained in final metadata. Original tool IDs, item association, final argument snapshots and required source terminals still validate under loss consent. Existing conversion-v25 binding identity/request/result semantics, native identities and package dependency directions are unchanged.

## Explicit Bedrock native complete JSON conversion

The existing Conversion package owns `BedrockConversion`, `BedrockContentConversion` and `BedrockGenerationConversion`. Static `LlmProtocolConverter` now recognizes a separate Nova/Converse complete JSON pair plus same-protocol native copies. Mixed pairs with the four text protocols fail explicitly; cross-protocol `LlmProtocolStreamConverter` rejects Bedrock streams before processing. No provider references another provider or Conversion.

```mermaid
classDiagram
    IBedrockNovaAdapter <|.. ConvertingBedrockLlmProvider
    IBedrockConverseAdapter <|.. ConvertingBedrockLlmProvider
    ILlmCredentialSupport <|.. ConvertingBedrockLlmProvider
    ConvertingBedrockLlmProvider --> ILlmProvider : borrowed fixed native upstream
    ConvertingBedrockLlmProvider --> LlmProtocolConverter : explicit request and response
    LlmProtocolConverter --> BedrockConversion : native JSON pair
    BedrockConversion --> BedrockContentConversion : containers and original tool IDs
    BedrockConversion --> BedrockGenerationConversion : explicit format and layout
    LlmConversionOptions --> BedrockNovaRequestFormat
    LlmConversionOptions --> BedrockConverseInferenceFormat
```

`ConvertingBedrockLlmProvider` declares only the two Bedrock adapters and delegates credential support to its fixed native supplier. Existing `ConvertingLlmProvider` still declares only the original four adapters; its configuration rejection for a Converse route remains intact. Converters cannot nest. Same-protocol native streams yield original event instances, preserving supplier-owned weak frame attachments; a cross-protocol stream fails before credential/HTTP acquisition. Neither wrapper owns the supplier, credential source, cache or HTTP factory.

Every native-pair request explicitly chooses MessagesV1 versus Nova2 envelope policy. Model-specific topK/reasoningConfig additionally requires a Direct versus NestedInferenceConfig Converse layout; conflicting or wrong locations fail rather than merge or lose fields. The original schema, IDs, result status, media containers and known counters remain JSON; no universal message model or business coordinator is introduced. Signed/reasoning, documents, policy/cache/hosted blocks, text outputConfig and strict tool guarantees remain native-only. Unknown supported-container extensions are diagnosed and require explicit loss consent; required counts/association/source structure cannot be bypassed by that consent. No source fields are recursively scanned inside business JSON/Schema.

New `bedrock-json-conversion-v1` fingerprints include full fixed upstream identity and explicit options. Default-omitted enum fields preserve original conversion-v25 option bytes and all prior four-protocol Sessions. Native AWS/core interfaces, enums and identities remain unchanged. Conversion still depends only on LLM; test-only shared JSON is embedded in the two acceptance assemblies.

The native request context also snapshots validated historical tool IDs. Contextual response conversion rejects reuse by a new call even with AllowLoss; it never changes a provider ID or infers association by function name. Two pure-context cases were observed failing before the guard was added; two public HTTP cases cover both native directions. Request/response-only static APIs remain stateless beyond any context explicitly supplied by the caller.

## Bedrock logical stream data conversion

The Conversion package adds a separate `BedrockProtocolStreamConverter` because Converse source names live outside JSON while Nova uses a complete inner union envelope. The four-protocol stream converter keeps its existing discriminator contract and rejects native cross-stream use; no public universal message/transport coordinator is introduced.

```mermaid
classDiagram
    BedrockProtocolStreamConverter --> BedrockStreamState : per-call native lifecycle
    BedrockProtocolStreamConverter --> BedrockStreamFields : bounded loss diagnostics
    BedrockProtocolStreamConverter --> BedrockStreamConversionResult : independent source and target JSON
    BedrockStreamState --> BedrockStreamToolArguments : original index and finite UTF-8 argument buffer
    BedrockProtocolStreamConverter --> LlmConversionContext : optional immutable request history
```

Only common text/ordinary-tool native events map. Original indices/IDs/fragments/ordering remain native; malformed arguments, duplicate properties, historical-ID reuse, invalid source state and native-only opaque/execution blocks fail even with loss consent. Terminal candidates wait for a caller-confirmed normal source end and disposal; EOF never invents a stop. Resource/diagnostic state is finite and default-omitted nullable policies preserve preceding serialized options. The result exposes logical EventType, source event name and complete original JSON without a fabricated binary frame. This data-layer API does not acquire HTTP/credentials or perform SDK-native transport composition. Its 139 pure regressions and independent 15-event source/target declarations are distinct from supplier/live acceptance.

## SDK composition of native logical streams

The existing Bedrock decorator now composes the dedicated data converter with one selected native adapter enumeration. Request conversion occurs before acquisition, the native stream is enumerated once, and `Complete` runs only after source enumeration/disposal and final cancellation succeed. Same-protocol streams bypass mapping and return original event objects; the four-protocol decorator still advertises no Bedrock interfaces.

```mermaid
sequenceDiagram
    participant SDK as Public Bedrock client
    participant Wrapper as ConvertingBedrockLlmProvider
    participant Native as Fixed native adapter
    participant Mapper as BedrockProtocolStreamConverter
    SDK->>Wrapper: Explicit target/request/options
    Wrapper->>Native: One converted native stream call
    loop Known source logical events
        Native-->>Wrapper: Original event/JSON/name
        Wrapper->>Mapper: Whole JSON and source name
        Mapper-->>SDK: Incremental text/tool events
    end
    Native-->>Wrapper: Normal end and async disposal
    Wrapper->>Mapper: Complete after cancellation check
    Mapper-->>SDK: Original stop and usage metadata
```

Converted Converse logical names and Nova explicit types identify target JSON without pretending a binary header/frame exists. Public conversion metadata retains original source JSON/diagnostics, while the direct result additionally keeps the source event name. Original binary attachments are kept only on original identity-stream event instances. The historical `bedrock-json-conversion-v1` default identity stays byte-compatible because new nullable resource policies are omitted by default; explicit policies change the full target fingerprint. AWS/core/four-protocol identities and package dependency directions stay unchanged.

Source tests explicitly include async-only iterator disposal failure; new native AWS tests preserve their existing actual source-disposal coverage rather than claiming every older native path was strengthened. No live/model/Linux/remote CI claim is added. Broader native stream blocks and mixed text-protocol mappings remain open.

## Optional LLM protocol scope declaration

`ILlmProtocolSupport` belongs to the LLM capability. Its optional SupportsProtocol callback accepts a single known protocol during configuration, after target flags are validated and before invocation. Every target must be allowed, including currently unselected targets. The positive declaration never replaces a physical adapter or optional-operation implementation. Legacy adapters without the contract retain interface inference. This is an immutable capability declaration, not model discovery, route selection or a cross-capability coordinator.

```mermaid
classDiagram
    ILlmProtocolSupport <|.. ConvertingLlmProvider
    ILlmProtocolSupport <|.. ConvertingBedrockLlmProvider
    LlmConfiguration --> ILlmProtocolSupport : optional per-target scope restriction
    LlmConfiguration --> ILlmProvider : physical adapters still required
    ConvertingLlmProvider --> ILlmProtocolSupport : validate fixed upstream when declared
    ConvertingBedrockLlmProvider --> ILlmProtocolSupport : validate fixed upstream when declared
```

The current four-protocol and Bedrock-pair matrix is unchanged. The declaration prevents unsupported protocol combinations from being enabled solely because a wrapper exposes an interface. No protocol enum values, target serialization, binding algorithms, credentials, native transports or package dependency directions change. The entry still references only Abstractions; providers do not gain references to Conversion. No live/provider/model or remote CI acceptance is implied.

## Four-text to Converse complete data conversion

The Conversion package adds private Converse codecs around the existing per-call document. No capability/provider references or core interfaces change at this data-only contract. The native decorator still exposes the native pair. Complete directionality is explicit: four-text request -> Converse request, Converse response -> four-text response. Inverse operations and mixed streams fail before processing; native Nova/text remains pending.

```mermaid
flowchart LR
    Text[Four text request shapes] --> Reader[Private request reader]
    Reader --> Writer[Private Converse writer]
    Writer --> Native[Converse request JSON]
    Reply[Converse response JSON] --> ResponseReader[Private Converse response reader]
    ResponseReader --> Outputs[Four native response writers]
    Context[Immutable request model and historical IDs] --> ResponseReader
```

Schemas retain constraints and exact numbers, with output schema serialized only at the native string boundary. Images use explicit inline Base64 without fetching. Tool results retain JSON versus text identity; only adjacent pure tool items coalesce. Converse has no response ID/model body fields, so IDs are synthetic non-resumable SDK labels and model labels come from the request context (empty without context). Required usage/latency validate without invention. Unknown ordinary fields are diagnosed; tool association, execution guarantees and opaque content cannot be bypassed with loss consent. Model-specific reasoning remains separate work. These are offline protocol claims, not real AWS acceptance.

## Public text SDK composition over fixed Converse

`ConvertingBedrockLlmProvider` additionally implements the existing four text adapters. Its optional `ILlmProtocolSupport` declares them only for fixed Converse; fixed Nova still declares just the native pair. Configuration requires both declaration and physical adapter, so incomplete operation matrices cannot be configured accidentally. Complete calls reuse the existing private conversion/context, invoke Converse once and convert its reply, preserving normal target metadata and original upstream JSON. Mixed text streams fail before native acquisition/HTTP. The original four-text decorator still rejects Bedrock fixed upstreams, and both decorators now reject nesting in either direction.

```mermaid
classDiagram
    ILlmProtocolSupport <|.. ConvertingBedrockLlmProvider
    IChatCompletionsAdapter <|.. ConvertingBedrockLlmProvider
    IResponsesAdapter <|.. ConvertingBedrockLlmProvider
    IClaudeMessagesAdapter <|.. ConvertingBedrockLlmProvider
    IGeminiAdapter <|.. ConvertingBedrockLlmProvider
    ConvertingBedrockLlmProvider --> IBedrockConverseAdapter : single fixed complete call
```

No core interface/enum, package edge or universal coordinator is added. Historical default wrapper binding bytes remain unchanged; existing route protocol flags, full upstream and options participate in session identity. Native Nova/Converse logical streams retain their own state machine. Supported conversion directions and stream modes are defined by the conversion package support matrix.

The explicit Nova2 native conversion policy now also checks high reasoning against maxTokens. It rejects this contract conflict before upstream signing/HTTP, without altering the supplied limit or reasoning strength. MessagesV1 and native supplier passthrough are not reclassified by model-name inference. The positive full v2 fixture uses medium with its original limit; high without the limit and high/limit negative cases are distinct.

## Converted Responses output IDs and native continuation ownership

The existing core Responses client checks `LlmResultMetadata.Conversion` before registering a complete/event response ID. Converted JSON remains intact; conversion metadata explicitly distinguishes output labels from native upstream Responses objects. No prefix heuristic, new public contract, dependency edge, target policy or cache coordination mechanism is introduced. Native identity results/events still register ownership, and existing whole-target/session continuation validation remains in place. New converted labels fail ownership lookup before another adapter call. No background purge of old cache entries is performed; older records still encounter the converter continuation guard.

```mermaid
flowchart LR
    Result[Complete result or lifecycle event] --> Kind{Conversion metadata present?}
    Kind -->|yes| Return[Return original JSON and metadata]
    Kind -->|no| Bind[Register native response ownership]
    Bind --> Return
```

## Explicit Converse model request dialects

The existing Conversion package owns `BedrockConverseModelDialect` and private `ConverseTextReasoning`. The existing options record selects Anthropic versus AmazonNova2 explicitly; default omission remains byte-compatible with preceding bindings. Existing canonical request reading, native common settings and output Schema writing remain separate from model fields. No capability interface/enum or provider package edge changes. The AWS supplier stays raw and never references Conversion.

```mermaid
flowchart LR
    Caller[Explicit immutable dialect/layout options] --> Mapper[Private Converse model settings mapper]
    Document[Private per-call request document] --> Mapper
    Mapper --> Anthropic[thinking / output_config.effort / top_k]
    Mapper --> Nova[reasoningConfig / topK with explicit wrapper]
    Common[Common inference and outputConfig Schema] --> Request[Single native Converse request]
    Anthropic --> Request
    Nova --> Request
```

Anthropic manual budgets remain original and below the explicit original maxTokens; adaptive/off/display and qualitative effort use their native model fields. Nova2 numeric budgets require caller-selected qualitative replacement with loss consent and diagnostics; no numeric ratio is estimated. High/limit/sampling/forced-tool/prefill/null/mode conflicts fail before acquisition, without silently deleting controls. Explicit policy changes participate in the same whole-target/session identity. Signed/reasoning/redacted response and history blocks remain hard boundaries; request-setting support does not imply full reasoning round-trip or streaming support. Those are continuing SDK requirements.

## Explicit Claude / Converse Anthropic opaque complete data

Private `ConverseAnthropicReasoning` wraps exact native thinking/signature/redacted branches. The existing private document carries a per-operation flag set only for Claude -> Converse requests or Converse -> Claude replies with explicit Anthropic dialect. Existing request reading/response writing accept its private block kind only under that flag. Other protocols/defaults keep their opaque-state failures. No public universal reasoning type, capability interface, package dependency edge, provider feature or business coordinator is introduced.

```mermaid
flowchart LR
    Scope[Explicit Anthropic + Claude/Converse operation] --> Flag[Private per-call permission]
    Claude[Claude thinking / redacted_thinking] --> Codec[Private exact-branch codec]
    Native[Converse reasoningContent] --> Codec
    Flag --> Codec
    Codec --> Data[Existing ordered private message blocks]
    Data --> Out[Native envelope writer]
```

The codec preserves text/signature strings and redacted Base64 without interpreting or authenticating them. Role/Unicode/exact union validation prevents repaired or truncated opaque content. Historical message containers are not coalesced. A request or reply containing opaque Anthropic blocks cannot bypass any diagnosed conversion loss with ordinary AllowLoss consent. Original source snapshots, request model/history context and existing tool ID validation remain in place. The application must replay the full previous history against the same actual model/complete target/session; the pure converter has no origin discovery or session store. Public SDK target binding and native transport disposal remain separate responsibilities. Same-protocol native copies remain raw and unchanged.

## Public SDK signed Anthropic historical replay

No new client interface, target/session cache shape or supplier dependency is added. Existing Claude complete calls dispatch to `ConvertingBedrockLlmProvider`, which reads the explicit Anthropic policy, invokes its fixed native Converse adapter once and maps complete native JSON after successful source completion/disposal. The application supplies all previous messages plus the unmodified first-result content for the second call; the same existing full target/session binding is resolved before native acquisition. The codec does not own history storage, execute tools, validate signatures or choose another model.

```mermaid
sequenceDiagram
    participant App as Application-owned history
    participant SDK as Existing Claude client and bound decorator
    participant Native as Native Converse adapter
    App->>SDK: Complete original history / same SessionId
    SDK->>Native: Native request with opaque blocks intact
    Native-->>SDK: Full JSON after EOF/disposal/cancellation checks
    SDK-->>App: Complete Claude content / original native metadata
    App->>SDK: All previous messages + unmodified returned content + results
    SDK->>Native: Exact ordered follow-up / same complete target
```

Independent native request/reply/follow-up goldens verify actual two-call composition, both auth paths, unchanged opaque data and tool associations. Wrong declared scope, field loss, late native faults and changed policies cannot release success or cause another implicit invocation. Signature-origin/cryptographic validity and real model acceptance remain upstream concerns; other families, inverse complete mapping and mixed stream state machines stay pending.

## Embedding upstream error ownership

```mermaid
classDiagram
EmbeddingUpstreamException --> ReadOnlyMemory : copied original Body bytes
EmbeddingUpstreamException : +int StatusCode
EmbeddingUpstreamException : +string ResponseBody
EmbeddingUpstreamException : +string ContentType
```

The existing text constructor/property contract remains available; the additive byte constructor is capability-local and carries no retry, conversion, supplier field interpretation or cross-capability dependency. Native adapters determine error outcomes after their own HTTP ownership boundaries.

## Native deployment-scoped Azure Embedding

`Embedding.Azure` depends only on Embedding, Infrastructure and standard HTTP support. It implements the existing IEmbeddingAdapter with a complete resource/deployment/version/API Key target. Public routing Model stays metadata; optional native BodyModel is explicit and otherwise absent. Deployment dots and root prefixes remain intact, the deployment is a single escaped segment and api-version one escaped query value. No v1 migration, login, discovery or provider-peer/other-capability reference is added.

```mermaid
classDiagram
IEmbeddingAdapter <|.. AzureEmbeddingAdapter
AzureEmbeddingAdapter --> AzureEmbeddingOptions : complete native target
AzureEmbeddingAdapter --> AzureEmbeddingPayload : original input and request snapshot
AzureEmbeddingAdapter --> AzureEmbeddingJson : strict complete native JSON
AzureEmbeddingAdapter --> AzureEmbeddingResponse : actual input count and native index association
AzureEmbeddingAdapter --> HttpBodyReader : raw byte/length/EOF boundaries
AzureEmbeddingAdapter --> EmbeddingResult : unchanged native object
AzureEmbeddingAdapter --> EmbeddingUpstreamException : original error bytes/status/type
```

Text and token scalar/batch boundaries remain original, without tokenization, trimming, splitting or inferred defaults. Response vectors retain original order and indices; all request input indices must be covered exactly once. Explicit dimensions/encoding and consistent finite float/Base64 width are validated without converting raw values or inventing usage/model metadata. HTTP/API errors retain complete bytes, including HTTP 200 native errors and binary HTTP failures. Complete byte/length/read/strict-JSON/EOF/disposal/final-cancellation checks precede delivery. The factory remains borrowed and each call owns its HTTP resources, with no retry, provider switch, stream conversion or shared LLM/Audio/Image/Video state.

### Native Rerank JSON containers and errors

`RerankResult` accepts native object or array JSON and clones it without adding a normalized envelope. Supplier adapters retain responsibility for native success/error detection, complete index/document association and empty-result rules. Existing object constructors/results remain valid. `RerankUpstreamException` preserves its existing text constructor, StatusCode and ResponseBody while adding copied raw Body bytes and optional ContentType; byte-constructed errors use strict UTF-8 only when the text projection is requested. No dependency or cross-capability coordinator is added.

```mermaid
classDiagram
class RerankResult {
  +JsonElement Data
  +RerankResultMetadata Metadata
}
class IRerankAdapter {
  +RerankAsync(request)
}
class RerankUpstreamException {
  +int StatusCode
  +string ResponseBody
  +ReadOnlyMemory~byte~ Body
  +string ContentType
}
IRerankAdapter --> RerankResult : validated native snapshot
IRerankAdapter --> RerankUpstreamException : original native failure
```

### Native SGLang reranking

`Rerank.SGLang` references only Rerank, Infrastructure and standard HTTP support. `SgLangRerankOptions` binds a caller-owned complete API root, configured served-model identity, explicit Anonymous/BearerToken mode, independent credentials/target identity, named HTTP client and positive 32/64 MiB request/response byte policies. SGLang v0.5.19 has no native request model selector, so both public/configured models stay metadata; no model field is injected. The adapter appends rerank under the explicit root, without hosting a server or probing its model.

```mermaid
classDiagram
class IRerankAdapter
class RerankResult
class SgLangRerankAdapter {
  +RerankAsync(request)
}
class SgLangRerankOptions {
  +Uri BaseAddress
  +string Model
  +SgLangRerankAuthentication Authentication
  +int MaxRequestBytes
  +int MaxResponseBytes
}
class SgLangRerankItem {
  +int Index
  +double Score
  +JsonElement Data
  +JsonElement Document
  +JsonElement MetaInfo
}
class HttpBodyReader
SgLangRerankAdapter ..|> IRerankAdapter
SgLangRerankAdapter --> SgLangRerankOptions
SgLangRerankAdapter --> HttpBodyReader : Infrastructure raw transport only
SgLangRerankAdapter --> RerankResult : original native array
RerankResult ..> SgLangRerankItem : supplier-owned SgLangRankings view
```

The supplier snapshots native query/documents (text or original text/image_url/video_url parts), instruct, nullable positive top_n, return_documents and unknown JSON without tokenizing, rendering, fetching media, flattening or adding defaults. Exact top_n greater than input count caps expected result count only. Native root score/index arrays retain original ranking order and precise JSON, with unique exact input indices, complete expected count and matching required text echoes. Finite scores are not probability-clamped, sorted or recomputed. Optional meta_info stays native/absent/null, without estimated usage. Unsupported Jina envelopes, incomplete/wrong associations and unverifiable rendered multimodal echoes fail explicitly; explicit false return_documents avoids the pinned string-echo limitation for multimodal documents.

Bounded raw read, declared-length/target checks, strict Unicode/duplicate-member validation, isolated authentication, normal EOF/stream-response-client disposal and final cancellation gate publication. Native HTTP/200 errors keep their raw status/bytes/content type. SSE is refused before reading a successful stream. Eighty-eight supplier offline cases plus all 559 existing Rerank-family regressions verify these contracts without a live server/model/quality claim. No provider-peer/cross-capability reference, common business coordinator, login, model catalog, server lifecycle or gateway feature is introduced.

### Explicit compatible rerank wire

`Rerank.OpenAICompatible` implements one explicit object/results/index/relevance_score wire in its own supplier package. It references only Rerank, Infrastructure and standard HTTP, with no changes to Cohere/Jina/SiliconFlow/SGLang validation or core interfaces. Its complete caller-configured API root, actual model, target identity, named client, explicit Anonymous/Bearer mode and 32/64 MiB positive byte policies form one selected upstream. There is no default hosted endpoint, model catalog, format guessing or generic cross-capability business layer.

```mermaid
classDiagram
class IRerankAdapter
class OpenAiCompatibleRerankAdapter {
  +RerankAsync(request)
}
class OpenAiCompatibleRerankOptions {
  +Uri BaseAddress
  +string Model
  +OpenAiCompatibleRerankAuthentication Authentication
  +int MaxRequestBytes
  +int MaxResponseBytes
}
class RerankResult
class OpenAiCompatibleRerankItem {
  +int Index
  +double RelevanceScore
  +JsonElement Document
  +JsonElement Data
}
class HttpBodyReader
OpenAiCompatibleRerankAdapter ..|> IRerankAdapter
OpenAiCompatibleRerankAdapter --> OpenAiCompatibleRerankOptions
OpenAiCompatibleRerankAdapter --> HttpBodyReader : Infrastructure bounded bytes only
OpenAiCompatibleRerankAdapter --> RerankResult : original native object
RerankResult ..> OpenAiCompatibleRerankItem : provider-owned view
```

The actual model maps to native body model while the public alias stays metadata. Native string query, nonempty opaque JSON candidate arrays, unknown settings, nullable top_n/return_documents and exact numbers remain unchanged. No text rendering, tokenization, content filtering, media fetch or option default is added. Expected result count is min(positive top_n,input count), or input count for absent/null. Native candidates' actual model/semantic acceptance remains upstream responsibility.

Original results order, finite relevance_score values without probability-range restrictions, exact unique input indices and complete expected count are validated. Echoes must preserve original JSON, a native text wrapper of the original, or all original object fields; explicit null and missing remain distinct. Required echoes are never fabricated. Root identity/usage may be absent/null, while present known usage counters must be exact nonnegative integers without estimation/summing. Complete raw JSON and provider views retain unknown fields and original precision. SGLang score arrays and arbitrary alternative envelopes are rejected, rather than converted.

Raw errors preserve bytes/type/status, including native HTTP200 failures and malformed type values. Snapshots, bounded read/declared length, actual target/method, isolated auth, strict unknown-field Unicode/duplicates, normal EOF, owned resource disposal and final cancellation precede result publication. Successful SSE fails before body read. Ninety-seven supplier offline tests verify full wire, opaque/text association, unknown preservation and transport/lifecycle rejection. The preceding 647 Rerank-family regressions remain applicable; core and existing suppliers are unchanged by this package. Live model/service/relevance behavior remains unverified.

### Additive native LLM error bytes

The LLM capability preserves LlmUpstreamException's existing text constructor, HttpStatusCode StatusCode and string ResponseBody. A separate byte constructor adds an independent copied Body and optional ContentType without changing existing supplier calls. Byte-based text projection is strict UTF-8; binary data is available without replacement decoding. Transport bounds, native error detection and any protocol event association remain supplier responsibilities; no shared cross-capability business layer is introduced.

```mermaid
classDiagram
class LlmUpstreamException {
  +HttpStatusCode StatusCode
  +string ResponseBody
  +ReadOnlyMemory~byte~ Body
  +string ContentType
}
class ILlmProvider
ILlmProvider ..> LlmUpstreamException : original native failure
```

### Native Moderations core contract

The LLM capability adds ModerationRequest/Moderation, IModerationsClient/Adapter and a ModerationsClient through the existing LlmClient. `LlmProtocol.Moderations=512` is additive: previous protocol values and existing target default flags do not change. A configured target must declare the flag and its provider must implement the native adapter; a support claim alone cannot bypass interface validation. No new package, dependency direction, normalized classification model or cross-capability coordinator is introduced.

```mermaid
sequenceDiagram
participant Caller
participant Core as ModerationsClient
participant Invocation as Existing LlmInvocation
participant Cache as Existing ILlmSessionStore
participant Native as IModerationsAdapter
Caller->>Core: Native Parameters, public Model, caller SessionId
Core->>Core: Validate JSON and snapshot before first possible await
Core->>Invocation: Resolve fixed complete target for Moderations
Invocation->>Cache: Recover or explicitly coordinate initial binding
Cache-->>Invocation: Original target and fingerprint
Invocation-->>Core: Target, actual model, credential, provider, metadata
Core->>Native: Native object with actual model, no stream injection
Native-->>Caller: Complete native Moderation.Data and metadata
```

The client retains original input and extension JSON without defining category thresholds, fetching media or turning model output into an application content policy. Only body model is mapped to the actual selected model. Native input/output shape validation remains supplier-owned; core guarantees object snapshot/identity and complete-target binding. Reserved model/stream controls and Undefined fail before selection; native parameters are frozen before cache/selection awaits. Existing Session protocol isolation, server/model/credential/adapter fingerprint drift rejection, no retries/failover and borrowed resource rules remain in effect. Twenty additional offline core cases establish these behaviors and stable enum values, bringing the core to 247 cases at this contract.

### Native OpenAI Moderations HTTP

`OpenAiLlmProvider` implements IModerationsAdapter explicitly inside the existing LLM.OpenAI package. Supplier-owned OpenAiModerationPayload/Response helpers validate native text batches and combined text/image_url input groups without invoking media services or changing other protocols' transport. Only the fixed target's actual model maps to body model; no stream switch or default model is added. Original positional results, native id/model/flagged/categories/scores/applied-input types and unknown/null/false/exact-number fields remain independent raw JSON. Present known labels/types are validated while absent/future data stays native. No category threshold or application content policy is implemented.

```mermaid
classDiagram
class IModerationsAdapter
class OpenAiLlmProvider
class OpenAiModerationPayload
class OpenAiModerationResponse
class HttpBodyReader
class Moderation
OpenAiLlmProvider ..|> IModerationsAdapter
OpenAiLlmProvider --> OpenAiModerationPayload : freeze native bytes and input boundaries
OpenAiLlmProvider --> HttpBodyReader : Infrastructure bounded raw read
OpenAiLlmProvider --> OpenAiModerationResponse : complete native association and fields
OpenAiLlmProvider --> Moderation : original data and complete-target metadata
```

The nullable MaximumModerationRequestBytes policy defaults effectively to 32 MiB and is JsonIgnore-WhenNull, preserving previous default HTTP/WebSocket binding bytes. Explicit values participate in the existing provider fingerprint; zero/negative fail at construction. MaximumBodyBytes bounds response/error bytes. Native API-Key credentials and actual model/root are fixed before factory creation, unrelated auth defaults are removed and caller-owned named-client organization/project policies remain explicit application configuration. No anonymous/external fallback occurs.

Raw HTTP/HTTP200 errors retain bytes/type/status through the additive core error contract. Request snapshots, byte/declared-length/actual-target checks, strict unknown-field JSON/Unicode/duplicates, normal EOF, owned resource closure and final cancellation gate publication. Native SSE fails before body reading. Classification ids do not enter Responses continuation ownership. No provider-peer or cross-capability reference, new package, content enforcement, media download, workflow/background host or billing feature is introduced. Actual model/service/label accuracy remains unverified.

## Native text Completions contract

The LLM capability adds `TextCompletions = 1024` without changing prior protocol values or default target serialization. `LlmClient.TextCompletions` uses the existing `LlmInvocation` for complete-target routing and coordinated Session affinity. Registration requires both the explicit target flag and an `ITextCompletionsAdapter`; a protocol-support claim alone is insufficient. Other providers and the conversion decorator acquire no implicit text-completion capability.

```mermaid
classDiagram
LlmClient --> ITextCompletionsClient
ITextCompletionsClient <|.. TextCompletionsClient
TextCompletionsClient --> TextCompletionRequest : native parameters snapshot
TextCompletionsClient --> LlmInvocation : same complete target binding
TextCompletionsClient --> ITextCompletionsAdapter : explicit provider implementation
ITextCompletionsAdapter --|> ILlmProvider
ITextCompletionsAdapter --> TextCompletion : full native JSON
ITextCompletionsAdapter --> TextCompletionEvent : native SSE JSON and metadata
TextCompletion --|> LlmJsonResult
TextCompletionEvent --|> LlmJsonEvent
```

`TextCompletionRequest` exposes only the public Model and native extension Parameters, including prompt. Absence/null, original text/token batch boundaries, suffix, echo, logprobs and unknown fields stay native; there is no canonical prompt/message conversion. The method owns stream mode; model/stream overrides and Undefined/malformed Unicode fail before cache work. The full request is frozen before the first asynchronous binding wait; actual-model mapping occurs only after selection. Result/event JSON, original indices and transport metadata are independent immutable snapshots; upstream text IDs are not indexed for Responses continuation. Provider-specific HTTP/SSE/body/terminal validation belongs to that supplier, with no new cross-capability coordinator, package dependency or shared business layer.

## DeepSeek native auxiliary tools

`Asgard.Loki.LLM.DeepSeek` references only LLM, Infrastructure and standard HTTP support. `DeepSeekToolsClient` is a supplier-only native extension for the model-free Search/Fetch APIs. It captures a fixed tools root, explicit Key, named client and byte policies, following the existing supplier-native client pattern. It is independent of generation adapters: these endpoints have no model selector, remote conversation or response continuation, so no fake LLM protocol, model route, Session binding, unified tool-execution abstraction or seventh capability is introduced. Existing LLM complete-target/model/credential/adapter Session contracts stay unchanged.

```mermaid
classDiagram
DeepSeekToolsClient --> DeepSeekToolsOptions : captures fixed service and explicit credential
DeepSeekToolsClient --> DeepSeekToolsPayload : native snapshot before transport awaits
DeepSeekToolsClient --> IHttpClientFactory : borrowed named client factory
DeepSeekToolsClient --> HttpBodyReader : bounded raw body and async source closure
DeepSeekToolsClient --> DeepSeekToolsResponse : native result structure only
DeepSeekToolsClient --> DeepSeekToolsResult : immutable full JSON and actual HTTP metadata
DeepSeekToolsClient --> LlmUpstreamException : original error bytes status and type
DeepSeekToolsPayload --> DeepSeekToolsJson : strict original Unicode and JSON
DeepSeekToolsClient --> DeepSeekToolsJson : strict native response parsing
```

Only fixed `search`/`fetch` POST endpoints are built under the configured root. The input page URL stays a JSON field sent to that root; neither it nor returned links/icons create local SDK requests. Native fields/unknown members, nullable metadata presence, empty results/content, ranked order, duplicate URLs, score values and original Markdown remain unchanged. Request validation covers documented types and Unicode scalar limits without adding defaults, trimming or guessing IP/model metadata. Response validation checks core structure and finite/integral numeric types without ranking thresholds or content interpretation.

The client owns per-operation messages/clients/responses/source streams but borrows the factory/handler. It selects exactly the configured Bearer credential, rejects other default authentication headers, captures actual URI/method before I/O and waits for bounded strict body EOF, async source and outer resource closure plus final cancellation before publication. Root native and HTTP failures retain raw bytes/status/type. Explicit new client construction changes fixed configuration; no credential discovery, cache, retry, failover, background reader or tool/model loop exists. The entry still references only Abstractions, and capabilities/supplier peers remain independent. The package adds one production project and one matching offline test project in DeepSeek solution groups.

### Native Hunyuan core contract

The LLM capability adds `LlmProtocol.Hunyuan = 2048`, `LlmClient.Hunyuan`, `IHunyuanClient`/`IHunyuanAdapter` and native request/result/event types. Prior protocol numbers and target defaults stay unchanged. Registration requires both an explicit flag and the actual native adapter; support declarations cannot bypass implementation validation. The core introduces no provider dependency, authentication implementation, cross-capability reference or canonical message representation. Converting providers do not implicitly advertise this protocol.

```mermaid
classDiagram
LlmClient --> IHunyuanClient : Hunyuan
IHunyuanClient <|.. HunyuanClient
HunyuanClient --> HunyuanRequest : freeze native PascalCase parameters
HunyuanClient --> LlmInvocation : complete target and Session binding
HunyuanClient --> IHunyuanAdapter : explicit native protocol
IHunyuanAdapter --|> ILlmProvider
IHunyuanAdapter --> HunyuanCompletion : complete Response envelope
IHunyuanAdapter --> HunyuanEvent : flat native SSE JSON
HunyuanCompletion --|> LlmJsonResult
HunyuanEvent --|> LlmJsonEvent
```

`HunyuanRequest.Model` serializes as PascalCase `Model`, while native extension parameters retain original Messages, tool schema/argument strings, tool associations, multimodal/reasoning/search data and unknown fields. Case-insensitive Model/Stream overrides, Undefined values and malformed Unicode fail before cache resolution. The whole body is frozen before the first asynchronous Session wait. The chosen method writes PascalCase Stream, and selection changes only Model to the bound actual model; the lowercase payload helper is not used.

Complete results own the full native Response envelope; flat streaming records and SSE metadata remain independent immutable snapshots. `Response.Id` is not projected onto the inherited lowercase Id accessor or Responses continuation ownership. Optional native indices, native finish reasons, disclaimer/search/usage tail fields and raw tool deltas remain unmodified. Native signing, framing, terminal/EOF/error and resource validation belong to the supplier adapter. The core neither infers completion nor executes, aggregates, converts or retries generation. Existing full server/model/credential/provider fingerprint, coordinated initial binding and borrowed dependency rules apply unchanged.

### Tencent native JSON/SSE and TC3

`LLM.Tencent` references only LLM, Infrastructure and standard HTTP dependencies. `TencentHunyuanProvider` implements the explicit Hunyuan adapter and External credential kind. Its application-owned `ITencentHunyuanCredentialSource` supplies immutable credentials once per call; stable source identity and logical principal remain independent of rotating SecretId/SecretKey/temporary Token. Source/principal drift and expiry fail at acquisition, dispatch and publication. No discovery, STS, refresh, key parsing or authentication heuristics are implemented. Native SSE uses the same signing and wire guards with a supplier-owned lifecycle.

```mermaid
classDiagram
TencentHunyuanProvider ..|> IHunyuanAdapter
TencentHunyuanProvider ..|> ILlmCredentialSupport
TencentHunyuanProvider --> ITencentHunyuanCredentialSource : borrowed once per call
ITencentHunyuanCredentialSource --> TencentHunyuanCredentials : immutable snapshot
TencentHunyuanProvider --> TencentPayload : frozen PascalCase JSON and Response envelope
TencentHunyuanProvider --> TencentTc3 : actual UTF8 body and API3 fixed canonical URI
TencentHunyuanProvider --> TencentWireGuard : signed wire snapshot through resource closure
TencentHunyuanProvider --> HttpBodyReader : bounded bytes and EOF only
TencentHunyuanProvider --> IHttpClientFactory : borrowed factory and owned per-call client
```

The native complete-body snapshot precedes credential waits and byte limits precede acquisition. TC3 signs actual application/json bytes, Host and action with UTC date/hunyuan scope and fixed canonical URI `/`; explicit optional SigningHost supports physical proxies without path inference. Region/temporary Token are explicit. Default credential/signing headers are refused; actual HTTP target/method/body/header mutation fails. Full raw HTTP/native errors and original complete Response envelope/choices/native finish reasons/unknown fields remain supplier-local. Results are withheld through EOF, byte/length/encoding checks, async source and HTTP/client closure, and final cancellation/source/principal/expiry validation. The core Session binding and Responses ownership rules do not change. No cross-capability state, conversion, history, retry, gateway or cloud administration layer is added.

The Tencent stream transport owns `TencentStreamState` and a bounded raw `TencentReadStream`; Infrastructure only frames SSE. Native flat PascalCase objects remain unchanged, including optional Index, tool/argument fragments, reasoning, disclaimer, usage/search/recommendation tails and unknown fields. A stable native Id is required, while Created may vary. Implicit zero is state-only and valid solely for unambiguous single-choice streams; multichoice association requires explicit indices. The state never assembles tools or invents indices, IDs, finish reasons or DONE.

```mermaid
sequenceDiagram
participant Caller
participant Native as TencentHunyuanProvider
participant Auth as Borrowed credential source
participant HTTP as Fixed native HTTP target
participant State as TencentStreamState
Caller->>Native: StreamAsync, explicit Session target
Native->>Native: Freeze native body and check bytes
Native->>Auth: Acquire once for bound stable principal
Native->>HTTP: TC3 signed exact bytes, Stream=true
loop Native SSE records
HTTP-->>Native: Original flat JSON and SSE metadata
Native->>State: Observe stable Id, native choice indices and finishes
alt Before first choice finish
Native-->>Caller: Original incremental event
else First finish and every subsequent record
Native->>Native: Bound and buffer complete ordered tail
end
end
Native->>State: All observed choices finished at normal EOF
Native->>Native: Close source/response/client; validate wire, identity, expiry, cancellation
Native-->>Caller: Release original terminal and metadata tail in order
```

A failure at EOF, async source/HTTP/client disposal, actual-wire mutation, source/principal/expiry or final cancellation prevents the whole pending terminal tail from being released. Late known generation for a finished choice and duplicate/missing/ambiguous terminals fail; other unfinished choices may continue and remain in that same ordered buffer. Byte/length/UTF8, maximum buffered-tail count and tracked-choice count are bounded; limit failures never truncate records. Native Hunyuan requires no OpenAI sentinel and rejects non-JSON DONE frames. Optional stream policy fields are omitted when null, retaining prior default complete-call identity bytes; explicit limits enter the identity.

TokenHub compatible calls use a separately configured existing OpenAI supplier, API Key and explicit Chat target/root. Test-only references verify full JSON/SSE and opaque Bearer keys including `|`; production Tencent still references only its own capability and Infrastructure. There is no credential-shape dispatcher, automatic TC3/OpenAI conversion, host migration or claimed live service acceptance.

### Native Spark core contract

The LLM capability adds `Spark = 4096`, `LlmClient.Spark`, `ISparkClient`/`ISparkAdapter`, `SparkRequest`, `SparkEvent` and `SparkCompletion`. Existing protocol numbers, target defaults and dependency directions stay unchanged. The explicit protocol flag requires the actual adapter interface; optional support claims cannot bypass it. No supplier dependency, WebSocket authentication/framing implementation or normalized Chat representation is added to the core. Converting suppliers do not implicitly acquire Spark support.

```mermaid
classDiagram
LlmClient --> ISparkClient : Spark
ISparkClient <|.. SparkClient
SparkClient --> SparkRequest : freeze native Parameters
SparkClient --> LlmInvocation : same complete target and Session coordination
SparkClient --> ISparkAdapter : explicit native protocol
ISparkAdapter --|> ILlmProvider
ISparkAdapter --> SparkEvent : each complete native JSON message
ISparkAdapter --> SparkCompletion : complete ordered native message window
SparkCompletion --> SparkEvent : immutable Events collection
SparkEvent --|> LlmJsonResult
```

`SparkRequest.Model` remains public SDK route metadata. The wire snapshot serializes only Parameters and writes the bound actual model to `parameter.chat.domain`; it never injects root model/stream, AppID, default settings or history. Only missing parameter/chat objects are created for that routing path. Explicit null/scalar paths, casing ambiguities, native domain/app_id overrides, Undefined values and invalid original Unicode fail before asynchronous cache/target work. Supplier configuration owns native header.app_id. Other native/unknown JSON remains unchanged, including similarly named nested business fields.

Spark complete calls return `SparkCompletion.Events`, a read-only copy of the whole ordered native message window with independent route metadata. Each immutable `SparkEvent.Data` retains the entire original message, all text/plugin entries, native sequence/status/SID, usage and extensions. There is no synthetic full-response envelope, first-text projection, usage accumulation, role rewrite or SSE metadata. A completion cannot be empty, contain null events or mix target metadata. Native sid is not projected onto the inherited lowercase Id accessor and does not enter Responses continuation ownership. The supplier owns actual WebSocket message assembly, byte/encoding limits, native errors, terminal validation and resource closure. Existing full server/model/credential/provider Session binding, final cancellation, borrowed dependency and no-retry/failover rules apply.

### Xunfei Spark native transport

`LLM.Xunfei` references only LLM and standard .NET WebSocket/cryptography APIs. `XunfeiSparkProvider` implements Spark/External only. AppId is fixed provider configuration; the borrowed credential source supplies one immutable Key/Secret/expiry snapshot for the bound stable principal. Borrowed factory/source/clock configuration identities and transmission policies enter the existing complete-target Session binding. The explicit HTTP(S) target maps only its scheme to WS(S), retaining the configured host/path; there is no model/version/key-format dispatcher or default model. The native request is copied and byte-checked before credentials, then sent once with fixed AppId and actual domain.

```mermaid
classDiagram
XunfeiSparkProvider ..|> ISparkAdapter
XunfeiSparkProvider ..|> ILlmCredentialSupport
XunfeiSparkProvider --> IXunfeiSparkCredentialSource : borrowed once per call
IXunfeiSparkCredentialSource --> XunfeiSparkCredentials : immutable principal and signing snapshot
XunfeiSparkProvider --> IXunfeiSparkWebSocketFactory : borrowed factory, owned socket
XunfeiSparkProvider --> SparkSigner : actual host/path and RFC1123 UTC HMAC
XunfeiSparkProvider --> SparkReceiver : bounded complete text-message bytes
XunfeiSparkProvider --> SparkState : separate native text and global states
XunfeiSparkProvider --> SparkCompletion : complete original message window
SparkState --> XunfeiSparkUpstreamException : native code and raw message, no HTTP status
```

The receiver joins only WebSocket fragments within a complete JSON message. Per-message/total bytes, logical message/fragment counts and terminal-window counts are bounded. Native sid remains fixed; choice sequence increases with gaps allowed. Header/text statuses are distinct, permitting plugin prefixes and a text-finished metadata window before global completion. Reserved text indices do not select or collapse candidates; all original plugin/text/usage/unknown fields remain in immutable events. Whole messages are buffered from first finish until both native completion states, explicitly initiated CloseOutput/normal peer acknowledgement, socket disposal and final identity/expiry/cancellation checks. CloseAsync is not used to silently consume late JSON. Extra/early/abnormal/absent close or data, errors and resource failures prevent the pending terminal window from being published. Complete mode collects this same operation once without text projection or usage accumulation.

Clock-driven per-call handshake and close deadlines are owned, while source/factory/clock/cache/coordinators remain borrowed. Errors retain native code/bytes/JSON without a manufactured HTTP status. Default handshake failure messages exclude the signed URL, and custom factories must keep it private and honor exact target/cancellation/no retry. No credential discovery/refresh, background receive, reconnect, conversion, tool execution, server-side conversation recovery or cross-capability coordinator is introduced. Actual service/model availability remains separate from offline protocol verification.

### Native Cohere v1 Chat capability contract

The LLM capability adds `CohereChat = 8192`, `LlmClient.CohereChat`, `ICohereChatClient`/`ICohereChatAdapter`, `CohereChatRequest`, `CohereChatCompletion` and `CohereChatEvent`. Prior flags and target defaults remain stable. A declared target requires the actual adapter interface; support declarations cannot manufacture native capability. No supplier reference, conversion pair, peer-capability dependency or generic business coordinator enters the core.

```mermaid
classDiagram
ICohereChatClient <|.. CohereChatClient
CohereChatClient --> LlmInvocation : complete target and explicit Session coordination
CohereChatClient --> CohereChatRequest : snapshot before cache await
CohereChatClient --> ICohereChatAdapter
ICohereChatAdapter --|> ILlmProvider
ICohereChatAdapter --> CohereChatCompletion : full native JSON
ICohereChatAdapter --> CohereChatEvent : original event_type and tool fragments
CohereChatCompletion --|> LlmJsonResult
CohereChatEvent --|> LlmJsonEvent
```

Only configured actual model and method stream mode replace root fields. Unknown fields, every history turn, native repeated-name tool call parameters/results, documents/citations, exact numbers and optional values retain their native structures. No generation settings, tool IDs, normalized messages, usage totals or defaults are synthesized. Reserved root routing fields, Undefined and malformed original Unicode fail before Session/cache selection; the immutable snapshot precedes its first asynchronous wait.

Native response_id and generation_id are separate optional identities, not inherited id or Responses continuation ownership. Events derive Type only from event_type, never a business type field or legacy is_finished flag; they carry no synthetic SSE metadata. IsTerminal denotes stream-end without asserting successful generation or tool execution. The supplier owns native transport/state/EOF/resource validation. Core tests use an in-memory adapter and independent whole native fixtures, so they establish no real service/model acceptance. Existing full-target drift, protocol affinity, borrowed ownership, no-retry and final cancellation guarantees apply to this additive entry.

### Native Cohere v1 Chat HTTP and NDJSON

`Asgard.Loki.LLM.Cohere` references only LLM, Infrastructure and standard HTTP. It implements ICohereChatAdapter with an explicit complete API root/actual model/Bearer target; Rerank.Cohere remains independent. CohereLlmOptions captures named project and positive request/body/record/total/tail policies in provider implementation identity. No v2 migration, supplier-peer reference, tool executor, cross-capability coordinator or host is introduced.

```mermaid
classDiagram
ICohereChatAdapter <|.. CohereLlmProvider
CohereLlmProvider ..|> ILlmCredentialSupport
CohereLlmProvider --> CohereLlmOptions : immutable binding policies
CohereLlmProvider --> CohereRequest : native snapshot and exact HTTP target
CohereLlmProvider --> CohereStreamState : supplier-owned lifecycle
CohereLlmProvider --> NdjsonReader : Infrastructure raw LF bytes only
CohereLlmProvider --> HttpBodyReader : Infrastructure bounded raw body only
CohereLlmProvider --> CohereChatCompletion : full JSON
CohereLlmProvider --> CohereChatEvent : unchanged native records
```

One POST appends chat to the caller-selected versioned/proxy root. The public core snapshots before Session waits; direct supplier calls snapshot before factory creation/await. Only actual model and method stream mode change; complete history, native call-parameters/results, citations, settings, exact numbers and unknown data are retained. A selected Bearer replaces default Authorization; unbound alternative auth, Accepts SSE negotiation or implicit project headers fail before sending. Actual URI/method is checked through publication. Factories/cache/coordinators stay borrowed, while each call owns all HTTP resources.

NDJSON frames preserve raw native event_type and tool index/parameter fragments without normalization or assembly. Known citation/search/tool records require their native array/object carriers; tool calls require native name/parameter-object pairs while optional delta fields preserve absence/null. One stream-start and stable native generation_id lead to one stream-end with native finish_reason/full response. Optional nested IDs/reasons and legacy is_finished must be consistent; independent response_id is never substituted or registered as Responses ownership. Unknown metadata is preserved. Native unsuccessful and future finish reasons remain visible without synthetic stop or success. First-end and subsequent metadata are bounded and held until EOF, strict UTF-8/JSON/declared lengths, resource closure and final cancellation. Missing/duplicate/late native generation, changed identities, explicit root errors, malformed tails, read/disposal/cancellation failures cannot first publish that terminal. Earlier delivered prefixes remain possible. HTTP/native errors retain actual status/body/type. These offline contracts do not establish model/service/account acceptance or output quality.

### Explicit Cloudflare compatible profile

The existing OpenAiLlmProvider executes account-scoped Workers AI Chat JSON/SSE and supported non-streaming Responses Create with an explicitly configured complete root, actual model, API token and protocol. No new package/dependency or provider-peer reference is introduced. Current Cloudflare service Responses support is GPT-OSS-only and non-streaming; the SDK does not advertise its other OpenAI operations on that service or infer eligibility from model names. Native ai/run text envelopes/SSE remain a separate explicit protocol.

```mermaid
sequenceDiagram
participant App as Application
participant Core as LLM complete-target Session
participant Provider as Existing OpenAiLlmProvider
participant Remote as Explicit Workers AI account root
App->>Core: Explicit Chat or non-streaming Responses request
Core->>Core: Bind root, actual model, token identity, adapter and protocol
Core->>Provider: Original native JSON snapshot
Provider->>Remote: One Bearer POST to chat/completions or responses
Remote-->>Provider: Complete native JSON or Chat SSE
Provider-->>App: Unchanged data after native integrity and resource closure
```

Full independent literals exercise tool call/result IDs, sparse indices, reasoning/encrypted items, structured settings, options.rejectIfBusy and unknown/exact values. Account-path drift fails before replacement I/O. Production dependency directions and six-capability boundaries stay unchanged.

### Native Workers AI text core contract

LLM adds `WorkersAiText = 16384`, `LlmClient.WorkersAiText`, `IWorkersAiTextClient`/`IWorkersAiTextAdapter`, `WorkersAiTextRequest`, `WorkersAiTextCompletion` and `WorkersAiTextEvent`. Prior protocol values, defaults and dependency directions remain unchanged. The explicit flag requires the physical adapter interface. No Cloudflare supplier, Infrastructure, peer capability, automatic conversion or business coordinator is referenced by this core contract.

```mermaid
classDiagram
IWorkersAiTextClient <|.. WorkersAiTextClient
WorkersAiTextClient --> LlmInvocation : complete target and explicit Session coordination
WorkersAiTextClient --> WorkersAiTextRequest : snapshot before first cache await
WorkersAiTextClient --> IWorkersAiTextAdapter
IWorkersAiTextAdapter --|> ILlmProvider
IWorkersAiTextAdapter --> WorkersAiTextCompletion : full native JSON envelope
IWorkersAiTextAdapter --> WorkersAiTextEvent : raw native SSE data including DONE
WorkersAiTextCompletion --|> LlmJsonResult
class WorkersAiTextEvent {
    +string Data
    +Nullable~JsonElement~ Json
    +bool IsTerminal
    +LlmResultMetadata Metadata
}
```

The actual model remains in the selected complete target for supplier URL construction; it is never injected into the native body. Only method stream mode is set. Request snapshots preserve complete prompt/messages, native tool associations/arguments, response format, optional values, exact numbers and unknown fields before Session waits. Reserved model/stream aliases, Undefined and malformed Unicode fail before cache access. Full account/server/model/credential/adapter/protocol binding, drift rejection, no retry/failover, borrowed dependencies and final cancellation stay unchanged.

The standalone native event avoids projecting non-JSON DONE into LlmJsonEvent. Data preserves original SSE data, optional Json owns a strict immutable native object, and EventName/EventId/RetryMilliseconds remain transport-only. Only literal [DONE] is terminal; business JSON type/done/response fields and event names cannot complete the call. The supplier must validate native lifecycle, bytes, EOF and resource closure before delivery. Completion retains the entire native envelope and no native ID enters Responses ownership. Core in-memory/fixture checks establish orchestration/data contracts, not native Cloudflare HTTP/service/model acceptance.

### Explicit bounded SSE transport

Infrastructure adds `SseReader.ReadBoundedAsync` without changing existing ReadAsync signatures/default behavior or dependency directions. The private BoundedReadStream counts whole raw bytes before decoding/frame allocation, including BOM, comments, control fields and delimiters. A positive budget and optional exact nonnegative expected length are validated without source Length/Position probes; over-budget data and short/long EOF fail. It owns only its wrapper, never the borrowed source. Cancellation is checked around reads, delivery and final enumeration; early consumer exit leaves source ownership unchanged.

```mermaid
sequenceDiagram
participant Provider as Supplier-owned lifecycle
participant Framer as Infrastructure SseReader.ReadBoundedAsync
participant Budget as Internal BoundedReadStream
participant Source as Borrowed raw stream
Provider->>Framer: Explicit byte budget, length and UTF-8 policy
Framer->>Budget: Read original bytes
Budget->>Source: Bounded observation without seeking/ownership
Source-->>Budget: Bytes or actual EOF
Budget-->>Framer: Verified bytes or raw budget/length failure
Framer-->>Provider: Original complete SSE frame
Provider->>Provider: Native terminal plus full EOF/closure/cancellation validation
```

No JSON, credentials, DONE, success state, retry or business coordination enters this transport primitive. Frames already consumed can precede later EOF/length failure; providers must delay native terminal delivery through complete framing and owned outer resource closure. Twenty added offline cases bring Infrastructure to98; no live/native model acceptance is claimed.

### Native Workers AI text supplier

LLM.Cloudflare references only LLM, Infrastructure and standard HTTP. CloudflareTextProvider implements IWorkersAiTextAdapter/API-Key support for one explicit native text format. Compatible Chat/Responses use the separately configured existing OpenAI supplier; production packages do not reference one another or other capabilities. Complete account/run root, actual namespaced model, credential identity, named factory and byte policies form one Session target. Model path segments are escaped once without collapsing separators or allowing dot traversal; route Model never enters the native body.

```mermaid
classDiagram
IWorkersAiTextAdapter <|.. CloudflareTextProvider
CloudflareTextProvider ..|> ILlmCredentialSupport
CloudflareTextProvider --> CloudflareTextOptions : immutable binding policies
CloudflareTextProvider --> CloudflareTextRequest : snapshot and exact URL model
CloudflareTextProvider --> CloudflareTextResponse : native text and error guards
CloudflareTextProvider --> HttpBodyReader : Infrastructure bounded raw bytes
CloudflareTextProvider --> SseReader : Infrastructure ReadBoundedAsync
CloudflareTextProvider --> WorkersAiTextCompletion : full native envelope
CloudflareTextProvider --> WorkersAiTextEvent : raw JSON or actual DONE
```

One POST preserves original prompt/messages/tools/settings/unknown values and writes only method stream mode. Direct request snapshot precedes factory creation; public snapshot precedes Session waits. No model/default/template/role/tool association or usage is synthesized. Native complete results require actual success/result.response, retaining the whole original envelope. Text SSE retains every raw JSON frame and transport identity, while actual DONE remains non-JSON control data. Native errors retain raw actual status/body/type, including errors after a held DONE. Duplicate/late data, missing DONE, malformed/truncated/encoding/length/byte/resource/cancellation tails cannot first publish terminal. DONE waits through full framing/EOF/owned closure/final cancellation; control-only tails create no fake events. Factories/cache/coordinators stay borrowed; actual URI/method is checked through final publication. Positive request/complete/SSE byte policies participate in provider identity. No automatic protocol/model guessing, retry/failover, tool execution, host, gateway or background workflow is introduced. Offline contracts do not establish live account/model/setting acceptance or output quality.

### Coze v3 fixed-service native chat

`LLM.Coze` references only LLM, Infrastructure and standard HTTP. CozeChatClient follows the supplier-native fixed-service pattern: the API selects a Bot, not an underlying model, so it introduces no fake UpstreamModel, model route, LlmProtocol, Responses continuation or generic business coordinator. Existing core Session binding remains unchanged. CozeChatOptions captures complete region/proxy/version root, Bot ID, target/credential identities, version, named borrowed factory and positive local byte policies. API token is supplied separately and never enters public options/metadata.

```mermaid
classDiagram
CozeChatClient --> CozeChatOptions : immutable fixed native target
CozeChatClient --> CozeChatTarget : native snapshot and exact request
CozeChatClient --> CozeChatResult : full acknowledgement/status/message envelope
CozeChatResult --> CozeChatMetadata : honest Bot service metadata
CozeChatResult --> CozeChatReference : persisted full-target native IDs
CozeChatClient --> CozeChatReference : explicit single GET queries
CozeChatClient --> HttpBodyReader : Infrastructure bounded raw bytes only
```

CreateAsync is one POST, immediately returning native code/msg/data/detail and state. RetrieveAsync/GetMessagesAsync each issue one explicit GET; no create-and-poll, sleep, completion synthesis or last-answer projection is implemented. UserId is explicit, conversation_id belongs in the query, bot_id/method stream are fixed client fields and native extensions retain all roles/content/types/tools/media references/settings/unknown values. No history/default user/usage/model setting is injected. The full body snapshot precedes factory creation or any await; invalid routing aliases, Undefined and malformed original Unicode fail first.

The reference contains only target fingerprint and native Conversation/Chat IDs, never an arbitrary URL or secret. It binds root/Bot/credential identity/key/version/implementation/policies and rejects wrong targets before I/O. Native Chat/Conversation/Bot echoes must match; message.id stays independent of chat_id. Fixed clients cannot reselect an upstream. Binding metadata does not authorize users; native permissions remain authoritative. Complete native success/error data is retained through strict JSON/bytes/length/actual URI/method/EOF/resource closure and final cancellation. All owned call resources close, the factory stays borrowed and no local cache or app workflow is introduced. Bot administration, model discovery, conversation CRUD, file/media transfer, training, billing and backend hosting remain outside scope. Offline native protocol checks establish no live region/Bot/option/model quality guarantee.

This is neither stream verification nor live Bot/model acceptance; no ordinary model Session/core interface change is involved.

### Native Coze two-level SSE

The same supplier-native CozeChatClient adds StreamAsync without changing model core/protocols/dependency directions or fixed-target reference identity. Infrastructure ReadBoundedAsync supplies only strict raw framing/byte/length checks; CozeChatStreamState owns native Chat/Message domains and real done. CozeChatEvent preserves raw Data/EventName/EventId/RetryMilliseconds, immutable known JSON, fixed Bot metadata and actual native references. Unknown opaque event data stays raw without an invented JSON object.

```mermaid
classDiagram
CozeChatClient --> CozeChatStreamState : call-local two-level lifecycle
CozeChatClient --> SseReader : Infrastructure ReadBoundedAsync only
CozeChatStreamState --> CozeChatEvent : native data and independent transport identity
CozeChatEvent --> CozeChatReference : actual native Chat/Conversation target binding
CozeChatEvent --> CozeChatMetadata : fixed Bot service identity
```

Chat.id and Message.id are distinct identity domains; message.chat_id/conversation_id/bot_id associate records, while opaque tool content and transport IDs remain untouched. Explicit identity/type/status drift fails. Repeated associations may be omitted within an established unambiguous chat without synthesizing payload fields. Multiple native answers/intermediate/tool/audio records stay separate; no content aggregation, tool execution, media decoding or workflow resume occurs. Known text-message deltas require message.completed before successful chat.completed; failed/requires_action may interrupt and remain original native outcomes.

Message completion is not global completion. Native Chat completed/failed/requires_action begins a bounded held tail; real done requires the documented bare or quoted DONE data with the actual done event name. Terminal/tail publication waits for full framing/EOF, declared lengths, owned stream/response/client disposal, unchanged actual HTTP target and final cancellation. Missing/duplicate/late/mismatched/encoding/framing/resource/error tails cannot first expose global terminals. Raw error events even after held done preserve actual status/type/data. Unknown future events remain raw; control-only tails create no synthetic frames. State message counts and held tail are explicitly bounded and fingerprinted. HTTP/native JSON errors remain errors; JSON acknowledgements do not trigger a poll fallback. The161-case complete supplier suite validates public native JSON/SSE locally; no live Bot/model/option/output quality claim or new global test-total claim is made.

### Dify fixed-app native chat

LLM.Dify references only LLM, Infrastructure and standard HTTP. DifyChatClient binds a complete API root, app API key, explicit Chatbot/Agent/Chatflow profile, target/credential identity/version, named borrowed factory and positive byte policies. The app config selects its underlying model remotely. No fake UpstreamModel, LlmProtocol, model Session/cache, peer capability dependency or common business coordinator is introduced. Existing core model routing remains unchanged.

```plantuml
@startuml
DifyChatClient --> DifyChatOptions : immutable fixed app target/profile
DifyChatClient --> DifyChatTarget : snapshot and exact native POST
DifyChatClient --> DifyChatRequest : explicit user/query/inputs and native parameters
DifyChatClient --> HttpBodyReader : Infrastructure bounded raw body
DifyChatClient --> DifyChatResponse : supplier-native schema/ID domains
DifyChatClient --> DifyChatResult : complete original JSON
DifyChatResult --> DifyChatMetadata : honest app service identity
@enduml
```

SendAsync performs one blocking chat-messages POST for Chatbot/Chatflow; Agent blocking is rejected before HTTP. Native optional conversation_id/file/version/name fields remain caller data. No default user/inputs/title, message-history flattening, media transfer, workflow hosting, polling, resume or underlying-model discovery occurs. Response id, message_id, task_id and conversation_id are different domains. A non-empty requested conversation is checked; a native Chatflow pause remains original paused data. Native errors preserve raw bytes/status/media. Strict JSON/Unicode, body budgets/declared lengths, method/complete target, EOF, resource closure and final cancellation are checked before success. Factory ownership stays with the application.

Native blocking coverage uses independent full windows and fault-injected local HTTP. Supplier-specific JSON/SSE examples introduce no implicit protocol conversion or live app/model acceptance claim.

### Dify native app SSE lifecycle

The same DifyChatClient adds StreamAsync without a core protocol/model/Session change. Infrastructure SseReader.ReadBoundedAsync supplies only strict raw framing/UTF-8/length/byte limits. DifyChatStreamState owns app-specific terminal rules and independent task/message/conversation/workflow/run identities. Original root event IDs and thought/file/node IDs do not become these bindings. DifyChatEvent owns immutable complete JSON, original SSE Data and separate EventName/EventId/RetryMilliseconds with honest app metadata. No tool, workflow or media execution occurs.

```plantuml
@startuml
DifyChatClient --> SseReader : Infrastructure bounded raw framing only
DifyChatClient --> DifyChatStreamState : call-local native profile/lifecycle
DifyChatStreamState --> DifyChatEvent : original data and independent transport identity
DifyChatEvent --> DifyChatMetadata : fixed app target
@enduml
```

Chatbot/Agent terminate natively at message_end; Agent closing full-answer message is not concatenated. A started Chatflow needs successful message_end then workflow_finished. Native failed/stopped/paused outcomes remain original data; stopped run finish may precede message_end. Native input-moderation/annotation direct answers can emit message_end without starting a run. This exception is accepted only without any observed workflow start, node event or known run identity; incomplete observed runs fail. Bare data-less ping is a control, never acceptance. Root event governs lifecycle; nested business event/type and node_finished cannot terminate a call.

All frames from the first ending stage are buffered within explicit tail limits through normal strict EOF, declared/raw-byte checks, actual method/complete URI, owned source/response/client closure and final cancellation. Original TTS/metadata may follow generation terminals and remain intact. Native errors after a terminal stage still fail before held terminal delivery. Duplicate/missing/late known generation or changed native identities cannot be silently repaired. No synthetic DONE/stop/answer/usage, retry, polling, reconnect, resume host or file transfer is added.

No live app/model/audio result or new full-suite/all-package run is claimed.

### Explicit Codex Responses in the OpenAI supplier package

CodexLlmProvider resides in LLM.OpenAI and implements only existing IResponsesAdapter/IResponsesCompactionAdapter plus explicit External credential support. The default OpenAiLlmProvider remains API-Key-only with unchanged binding bytes. No new package/core protocol/capability dependency or business coordinator is introduced. Both providers use one supplier-private OpenAiHttpTransport and OpenAiHttpStreamState; truly generic raw framing stays in Infrastructure. Authentication-specific checks enter as call-bound delegates rather than a second copied Responses implementation.

```plantuml
@startuml
IResponsesAdapter <|.. CodexLlmProvider
IResponsesCompactionAdapter <|.. CodexLlmProvider
ILlmCredentialSupport <|.. CodexLlmProvider
CodexLlmProvider --> CodexLlmOptions : immutable account and policies
CodexLlmProvider --> CodexAuthentication : borrowed stable-principal source
CodexAuthentication --> ICodexAccessTokenSource : exactly one acquisition
ICodexAccessTokenSource --> CodexAccessToken : immutable principal/account assertion
CodexAuthentication --> CodexHttpCall : fixed request and identity guards
CodexLlmProvider --> OpenAiHttpTransport : same supplier-native HTTP/Responses state
OpenAiLlmProvider --> OpenAiHttpTransport
OpenAiHttpTransport --> OpenAiHttpStreamState
OpenAiHttpTransport --> SseReader : Infrastructure framing only
@enduml
```

Complete target/root/actual model/credential/principal plus account/Beta/originator/source/policies/named factory/implementation form the existing full Session binding. The External identity never stores rotating tokens. Token sources/clocks/factories remain borrowed, and calls acquire exactly one token without login/refresh/retry/failover. Before the source await, requests snapshot original native input/settings/tools/schema/reasoning/unknown values. Only actual model and explicit Create stream selection are transport-owned; compact cannot stream. No instructions/store/defaults are inserted or unsupported settings deleted. Native backend acceptance remains upstream responsibility.

Each request carries selected Bearer/account and exact application/json without charset. Omitted native headers cannot come from unbound factory defaults. Source/principal/account/expiry and actual method/root/authentication/media are checked through EOF/owned resource closure/final cancellation. Shared native terminal/response identity rules with bounded tails preserve original events without tool/answer/usage assembly. Errors retain original bytes/status/media. Backend-specific endpoints are not advertised as stable public Platform APIs or live account/model access.

No live token/backend/model or new full-suite/all-package validation is implied.

### Codex opaque auxiliary search

The same LLM.OpenAI package exposes CodexSearchClient as a fixed-service auxiliary client. It reuses CodexAuthentication/CodexHttpCall for an explicit External principal and fixed account, while Infrastructure HttpBodyReader supplies bounded original body reads. No additional package, core protocol flag, fake model/Session, peer capability reference or search business coordinator is introduced. Target/credential/account/version metadata honestly describes a service rather than a selected generation model.

```plantuml
@startuml
CodexSearchClient --> CodexSearchOptions : immutable fixed service/account
CodexSearchClient --> CodexInput : snapshot full native JSON
CodexSearchClient --> CodexAuthentication : borrowed explicit source/principal
CodexAuthentication --> CodexHttpCall : precise target/auth/header guards
CodexSearchClient --> HttpBodyReader : Infrastructure raw bounded body only
CodexSearchClient --> CodexSearchResult : whole HTTP body/status/media
CodexSearchResult --> CodexSearchMetadata : honest fixed service identity
@enduml
```

Each SearchAsync call sends exactly one alpha/search POST, preserving original optional model/stream/unknown parameters without a schema/defaults or automatic model routing. The result retains a detached immutable raw byte window, actual status and raw content type, including JSON/text/binary/SSE/empty outcomes. A native HTTP200 object with an error-like property remains opaque body data, not an invented model answer or failure mapping. Non-2xx errors preserve complete bytes/status/media. All original method/root/account/source/expiry, byte/declared-length/EOF/closure/final-cancellation checks precede result delivery. No refresh/retry, local search, result URL download, usage or model terminal interpretation occurs.

### Ark native HTTP resource and terminal boundary

VolcengineLlmProvider preserves its existing constructor/interfaces and adds explicit immutable VolcengineHttpOptions. Supplier-private ArkRequest freezes/validates original JSON before factory/transport boundaries, owns actual model and method stream selection, and uses the explicit complete root/independent Key without suffix/host routing. ArkHttpTransport owns per-call requests, clients, responses and body streams; native state/errors remain in this supplier. It references only its own LLM capability, capability-independent Infrastructure and standard HTTP. No provider-peer reference, Compile Link, core protocol, shared model/audio coordinator or business host is introduced.

```plantuml
@startuml
IChatCompletionsAdapter <|.. VolcengineLlmProvider
IResponsesAdapter <|.. VolcengineLlmProvider
VolcengineLlmProvider --> VolcengineHttpOptions : immutable byte/tail/choice policies
VolcengineLlmProvider --> ArkRequest : full native snapshot and fixed target
VolcengineLlmProvider --> ArkHttpTransport : single owned HTTP call
ArkRequest --> ArkJson : original JSON/Unicode validation
ArkHttpTransport --> HttpBodyReader : Infrastructure raw bounded body
ArkHttpTransport --> SseReader : Infrastructure bounded raw framing
ArkHttpTransport --> ArkStreamState : supplier-native identities and endings
@enduml
```

Chat per-choice finish begins bounded tail retention but cannot replace native global DONE. Reading continues after DONE to verify normal EOF, declared/actual bytes, strict UTF-8/framing and late errors; subsequent data/repeated DONE is invalid. Responses requires its own consistent known native terminal ID/status, with known generation forbidden after terminal and unknown business objects preserved. Choice state is bounded by distinct native indices, not remote index magnitude; tools/arguments/usage remain raw without reconstruction. Unknown Chat root type extension values are not confused with the Responses type schema.

All ending-stage frames and JSON results wait until complete owned-resource closure, actual method/full URI/Host/auth/content validation and final cancellation. Async/sync/client disposal failures cannot first release terminal data. HTTP/native/binary errors preserve full original bytes/status/media. Borrowed factory/cache/explicit coordinator ownership stays with the application; generated calls are not retried or retargeted. The ark-http-v2 identity includes all policies and named client so old early-completion bindings cannot silently continue under new semantics. A full target/configuration change requires a new Session.

Historical standard-Ark integration results and the strict tool_choice=none failure remain independently recorded.

### Fixed-service Ark published Bot calls

VolcengineBotClient resides in existing LLM.Volcengine and reuses ArkRequest/ArkHttpTransport/ArkStreamState. It owns no model routing/cache or Responses continuation. The API's input model is a published application selector; actual returned model and model_usage can describe remote underlying model/endpoint choices. VolcengineBotMetadata labels only fixed server/Bot/target/credential/version, with the API Key held separately and privately. Caller-visible original data is never overwritten with a guessed model identity. No core protocol, capability dependency or common business coordinator is added.

```plantuml
@startuml
VolcengineBotClient --> VolcengineBotOptions : immutable published-app target/policies
VolcengineBotClient --> ArkRequest : original native history and reserved model/stream
VolcengineBotClient --> ArkHttpTransport : existing supplier-native Chat transport
VolcengineBotClient --> VolcengineBotResult : complete original JSON
VolcengineBotClient --> VolcengineBotEvent : raw frame/optional JSON and actual DONE
VolcengineBotResult --> VolcengineBotMetadata : honest application identity
VolcengineBotEvent --> VolcengineBotMetadata
@enduml
```

Each method makes one native chat/completions POST against an explicit complete Bots root. Original messages/group-chat/opaque user data, endpoint references, multiple model/plugin counters, references and tool associations remain native without execution, aggregation, retrieval or default injection. Model/stream root fields belong only to fixed Bot/method. Native error or actual DONE marks global termination after bounded EOF/length/UTF-8/owned closure/final target/cancellation checks; a choice finish or Responses-named business event cannot substitute it. The original DONE has no fabricated JSON. Factory ownership stays with the application. No Bot creation/admin, managed-agent migration, Session host, polling or file management occurs.

No live app/model/plugin acceptance or new full-suite/all-package validation is claimed.

### Explicit Coding Plan native profiles

Coding Plan reuses existing model-target providers independently: VolcengineLlmProvider appends Chat/Responses paths to explicit coding/v3/; AnthropicLlmProvider appends messages to explicit coding/v1/ with selected Bearer. There is no new package, protocol, provider-peer reference, host/model alias router or credential discovery. Each native call binds its own complete target/model/credential/configuration through existing Sessions; native result model fields are not rewritten. Profiles do not share published-Bot application identity or state.

```plantuml
@startuml
LlmOptions --> "explicit coding/v3 target" : independent root/model/credential
"explicit coding/v3 target" --> VolcengineLlmProvider : native Chat/Responses
LlmOptions --> "explicit coding/v1 target" : independent root/model/credential
"explicit coding/v1 target" --> AnthropicLlmProvider : native Messages / selected Bearer
VolcengineLlmProvider --> LlmTarget : existing complete-target Session
AnthropicLlmProvider --> LlmTarget : existing complete-target Session
@enduml
```

Messages missing-stop/late-error/resource/final-cancellation faults cannot release held success.

### Ollama compatible native endpoint profiles

Existing OpenAiLlmProvider and AnthropicLlmProvider independently implement the source-compatible native wire under explicit roots/models/credentials. Local placeholder Bearer follows documented external SDK usage; cloud Bearer uses a separate actual credential. Native Ollama Anonymous/API Key and NDJSON remain owned by OllamaLlmProvider. No production API, package, protocol, identity algorithm or dependency direction changes are needed; default supplier behavior stays unchanged.

```plantuml
@startuml
LlmOptions --> "explicit compatible OpenAI target"
"explicit compatible OpenAI target" --> OpenAiLlmProvider : Chat / stateless Responses / explicit compact
LlmOptions --> "explicit compatible Messages target"
"explicit compatible Messages target" --> AnthropicLlmProvider : native Messages / selected Bearer
LlmOptions --> "explicit native Ollama target"
"explicit native Ollama target" --> OllamaLlmProvider : native JSON / NDJSON
@enduml
```

Stateless Responses replays complete input; SDK Session affinity does not add remote storage. Compact raw output is opaque data; its ID is not a generated Responses ID. Local compact route support is distinct from unverified hosted compact availability. No server/CLI/login/model management/tool execution or native NDJSON conversion is added. No live optional-setting/model or full-suite/all-package verification is claimed.

### Native compatible TextCompletions in OpenAI supplier

OpenAiLlmProvider additively implements existing ITextCompletionsAdapter through explicit interface methods, alongside its separate Chat adapter. Core TextCompletions1024/request/result/event/client and complete-target Session contracts are reused without a new protocol/package/dependency. Targets explicitly declare native text support; the default Chat/Responses target declaration stays unchanged. Retired OpenAI service/model availability is not implied by configuring a current compatible endpoint.

```plantuml
@startuml
TextCompletionsClient --> ITextCompletionsAdapter : existing complete-target resolution
OpenAiLlmProvider ..|> ITextCompletionsAdapter : explicit native text methods
OpenAiLlmProvider --> OpenAiTextCompletionCall : original DOM snapshot / selected wire
OpenAiLlmProvider --> OpenAiHttpTransport : existing supplier-private bounded IO
OpenAiHttpTransport --> OpenAiTextCompletionStreamState : native text choices / actual DONE
OpenAiTextCompletionStreamState --> OpenAiTextCompletionJson : text/logprobs / exact indices
OpenAiLlmProvider --> TextCompletion : original native JSON
OpenAiLlmProvider --> TextCompletionEvent : original JSON / SSE identity
@enduml
```

Only configured actual model and method stream mode are owned. Native prompt/FIM/suffix/echo/logprobs/unknown fields and omission remain unchanged; hidden CLR container values are rejected in favor of explicit native JSON containers. No message conversion, model catalog, parameter clamping, FIM marker injection or execution is added. Text results do not acquire Responses continuation ownership.

Native text state tracks exact distinct nonnegative indices, bounds association count and keeps original sparse indices. One choice finish starts bounded held-tail processing while other choices continue. Repeated/late known choice generation, malformed carriers, early/missing/repeated DONE and post-DONE data fail. Unknown business type/ID remains data, independent from Responses state. Initial native errors retain their original event; late errors prevent held success. The existing shared HTTP loop accepts this supplier-owned text state without changing the other protocol branches or their original error policies.

Text request/body/errors/whole-SSE limits, actual wire and native media/UTF-8/framing/length, full owned-resource closure and final cancellation precede result/end delivery. Nullable MaximumTextCompletionRequestBytes and MaximumTrackedTextChoices are omitted from default identity serialization, preserving old default binding bytes; explicit policies enter existing binding normally. Borrowed HTTP factories/cache/coordinators are not released.

### Explicit DashScope compatible native profiles

Existing OpenAiLlmProvider owns native compatible Chat/Responses/Text operations, while AnthropicLlmProvider independently owns native Messages at apps/anthropic/v1/. Complete legacy/workspace/proxy root, actual model, credential and protocol are explicit target data; no model-prefix selection, domain migration, new supplier package or provider-peer reference is added. Optional native headers are application-owned named-client configuration; target Version tracks semantic changes outside provider options.

```plantuml
@startuml
LlmOptions --> "compatible-mode/v1 target" : explicit protocol/model/credential
"compatible-mode/v1 target" --> OpenAiLlmProvider : native Chat / Responses / Text
LlmOptions --> "apps/anthropic/v1 target" : selected Key or Bearer / model
"apps/anthropic/v1 target" --> AnthropicLlmProvider : native Messages
OpenAiHttpStreamState --> "Responses native lifecycle" : known reasoning/tool/search cannot reopen terminal
OpenAiHttpStreamState --> "Chat choices identity" : unknown business type/id stays raw
@enduml
```

Original reasoning/schema/search settings, FIM prompt and tool call/result/item IDs remain native, including exact/null/false/empty/zero and future fields. No sampling clamping, thinking-budget removal, automatic search tool insertion, local plugin/tool execution or billing calculation occurs. Message empty signatures and cache counters retain their upstream meaning; passing fields is not a model-effectiveness claim.

Supplier-private Responses classification includes documented reasoning_text/custom_tool_call_input/web_search_call lifecycle events, allowing them before terminal and rejecting reopens afterward. Unknown typed metadata remains raw. Chat uses choices-bearing frames for generated identity, preserves unknown nonstring type/business IDs and does not classify response.failed as a Responses failure. Actual native error event semantics remain intact. This corrects native fidelity within existing strict HTTP v2 behavior; identity serialization and default policy bytes stay unchanged.

Independent whole-window tests cover35 OpenAI profile/fault cases and15 Messages profile cases. Exact raw framing/resource/cancellation/terminal and Session association remain supplier/core responsibilities as before. Native text state remains separate from Chat and Responses. No live model/optional-setting or full-suite/all-package verification is claimed.

### Explicit DeepSeek native profiles

OpenAiLlmProvider implements native Chat, Responses and TextCompletions with three separately configured complete roots. AnthropicLlmProvider independently handles native Messages and selected ApiKey/Bearer authentication. DeepSeekToolsClient remains the separate model-free Search/Fetch operation; it does not supply model Sessions or execute returned tools.

For a Chat target that rejects `developer`, `OpenAiHttpOptions.MapChatDeveloperRoleToSystem` explicitly replaces the role in a copied Chat request, including SSE. The configured provider identity includes this opt-in; absent/default keeps the existing identity bytes. Native Responses does not apply the role mapping or synthesize missing reasoning history.

```plantuml
@startuml
LlmOptions --> "DeepSeek v1 target" : selected Chat model / credential
LlmOptions --> "DeepSeek origin target" : selected Responses model / credential
LlmOptions --> "DeepSeek beta target" : selected TextCompletions model / credential
"DeepSeek v1 target" --> OpenAiLlmProvider : native Chat
"DeepSeek origin target" --> OpenAiLlmProvider : native stateless Responses
"DeepSeek beta target" --> OpenAiLlmProvider : native text / FIM
LlmOptions --> "DeepSeek anthropic/v1 target" : selected Messages model / auth
"DeepSeek anthropic/v1 target" --> AnthropicLlmProvider : native Messages
OpenAiLlmProvider --> OpenAiHttpOptions : explicit Chat compatibility and binding
@enduml
```

Whole native input/output remains supplier data: Chat reasoning_content, Responses plain reasoning and custom apply_patch IDs/input, Messages unsigned thinking and remote/client tool links, and separate valid FIM suffix/logprobs/echo variants. No automatic response history, previous_response_id, model suffix stripping, effort mapping, signature invention, parameter repair or code/tool execution occurs. Responses requires native completed/incomplete/failed without DONE; text requires actual DONE with usage allowed on the last content choice; Messages requires message_stop. Existing complete-target Session binding and bounded closure/final-cancellation gates apply unchanged.

These offline results do not establish live model/setting effectiveness, Linux, full-repository tests or all-package verification.

### Explicit Moonshot and Kimi native profiles

Existing OpenAiLlmProvider owns compatible Chat/Partial/Responses and AnthropicLlmProvider independently owns native Messages. Platform and Coding roots, selected actual models, credentials and supported protocols are explicit complete-target data. No new package, capability protocol, public option, supplier-peer reference, region/plan inference or model-specific temperature/effort mapping is introduced. Partial remains an original assistant message with partial:true; it is not converted to TextCompletions.

```plantuml
@startuml
LlmOptions --> "platform or Coding v1 target" : explicit model / credential / protocol
"platform or Coding v1 target" --> OpenAiLlmProvider : Chat / Partial / stateless Responses
LlmOptions --> "anthropic/v1 or coding/v1 target" : explicit model / Key or Bearer
"anthropic/v1 or coding/v1 target" --> AnthropicLlmProvider : native Messages
OpenAiHttpStreamState --> "Responses summary part/text lifecycle" : before terminal only
OpenAiHttpStreamState --> "unknown future metadata" : preserve original business JSON
@enduml
```

Native tools and reverse result associations, reasoning summaries and optional original signatures, schema/effort/cache settings, exact/unknown/null/false/zero values and usage retain supplier meaning. Messages input_tokens excludes cache read/write counters; Chat/Responses input is already a native total. No calculated usage, encrypted reasoning, history, signature or tool output is synthesized. Native Responses outcomes, Chat DONE and Messages message_stop remain separate lifecycle contracts; held endings require normal EOF and all existing disposal/final-cancellation checks.

Supplier-private HTTP classification recognizes the four documented response.reasoning_summary_part.added/done and response.reasoning_summary_text.delta/done events. These retain their original frames before terminal and cannot restart generation afterward. Similar unknown names remain raw business metadata, without claiming their nested response IDs. Existing strict HTTP v2 binding domain, default option serialization and native text/Chat classification are unchanged.

Model/setting/Coding entitlement, current hosted legacy text, full-repository tests, Linux and all-package verification are not established by these offline scopes.

### Native MiniMax v2 Chat and separate Messages profile

Asgard.Loki.LLM.MiniMax implements the existing IChatCompletionsAdapter, explicit Chat-only protocol support and ApiKey credential support. It references its own LLM capability plus Infrastructure and standard HTTP. The native text/chatcompletion_v2 path, root base_resp business failures and ending/full-snapshot state belong to this supplier. Native Messages independently reuses AnthropicLlmProvider at an explicit anthropic/v1 root; no supplier-peer or cross-capability business dependency is added.

```plantuml
@startuml
LlmClient --> ChatCompletionsClient : existing public contract
ChatCompletionsClient --> MiniMaxLlmProvider : complete bound target
MiniMaxLlmProvider --> MiniMaxCall : frozen native request / selected authentication
MiniMaxLlmProvider --> MiniMaxStreamState : exact choices / native finishes / full snapshot
MiniMaxLlmProvider --> SseReader : bounded strict UTF-8 framing only
MiniMaxLlmProvider --> HttpBodyReader : bounded raw JSON/error bytes only
MiniMaxLlmProvider --> ChatCompletion : complete original JSON
MiniMaxLlmProvider --> ChatCompletionEvent : unassembled original frame / transport identity
LlmOptions --> AnthropicLlmProvider : independent native Messages profile
@enduml
```

Only selected actual model and method stream flag are owned. Native history, thought text/reasoning_content, tool IDs/argument fragments/results, optional settings, usage/sensitivity and unknown data remain original. A nonzero base_resp.status_code fails even under HTTP200 and preserves raw payload/status/media. No sampling/default repair, tool execution, retries, target fallback, media fetch, history subsystem or billing calculation occurs.

Supplier state distinguishes finish-bearing deltas from an optional later complete message snapshot repeating the same native reason. Every observed exact sparse choice must finish; interleaved unfinished choices can continue. Late generation, duplicate chunk finishes, identity/reason changes, duplicate snapshots and missing native endings fail. Optional actual DONE cannot replace native finishes, repeat or permit more events. All ending-stage frames wait through bounded normal EOF, exact length, owned async/sync source/HTTP/client/request closure and final cancellation. Even replaced request content retains explicit original-content disposal ownership.

MiniMaxLlmOptions positive request/response/whole-stream bytes, ending-stage count and tracked-choice count, plus named client, participate in provider identity. Existing complete-target Session coordination/cache contracts apply unchanged. The entry still references only Abstractions. No live model/setting, Linux, full-repository or all-package result is established.

### Explicit Mistral native Chat profile

Existing OpenAiLlmProvider accepts a complete selected Mistral root/model/credential and a ChatCompletions-only target. Native message and result shape fits the existing raw Chat contract; no new supplier package, public option, protocol, dependency or converter branch is needed. Whole body preservation includes message names, native image URL string/object forms, object/string function arguments, tool IDs/reversed results, seed/cache/schema/prefix settings and unknown exact/null/false/zero fields.

```plantuml
@startuml
LlmOptions --> "Mistral Chat target" : explicit root / model / credential / Chat protocol
"Mistral Chat target" --> OpenAiLlmProvider : native JSON / SSE
OpenAiLlmProvider --> ChatCompletion : full native thinking/text content
OpenAiLlmProvider --> ChatCompletionEvent : original array / mixed / string deltas
ChatCompletionsClient --> LlmInvocation : existing complete-target Session binding
@enduml
```

Thinking content retains nested text parts, original closed/signature fields and mixed-to-plain-string transitions. The SDK neither flattens reasoning nor regenerates IDs, reconstructs request subsets, renames token parameters, clamps settings or executes tools/media. Nonstandard caller data may be rejected upstream and is not silently repaired. Native finish_reason:error/length remains original; actual DONE is mandatory and cannot replace normal EOF/resource/final-cancellation checks.

These checks do not establish live model/setting behavior, Linux, full-repository or all-package validation.

### Native Perplexity Responses

Asgard.Loki.LLM.Perplexity implements the existing IResponsesAdapter with explicit Responses-only protocol support and ApiKey authentication. It references its own LLM capability, Infrastructure and standard HTTP factory support. The supplier owns the responses path, sparse native failure semantics, event sequence and response identity. No common protocol enum, supplier-peer dependency or shared business coordinator is added.

```mermaid
classDiagram
IResponsesAdapter <|.. PerplexityResponsesProvider
ResponsesClient --> PerplexityResponsesProvider : complete bound target
PerplexityResponsesProvider --> PerplexityCall : frozen original request / selected Bearer
PerplexityResponsesProvider --> PerplexityStreamState : sparse terminal / sequence / response ID
PerplexityResponsesProvider --> SseReader : bounded strict UTF-8 framing only
PerplexityResponsesProvider --> HttpBodyReader : bounded raw JSON / error bytes only
PerplexityResponsesProvider --> Response : full native status and output
PerplexityResponsesProvider --> ResponseEvent : original JSON and transport metadata
```

The explicit complete root appends only responses. Original input strings/arrays, tool calls/reversed results/call IDs, opaque signatures, native root response_format/reasoning, continuation and unknown values remain unchanged except selected model and method stream. Root models/preset/profile selectors cannot override the complete bound model; they fail before factory creation. Caller-driven previous_response_id uses the existing Session response-ownership contract, including explicit continuation with store=false. There is no model-name/hostname inference, automatic migration, fallback, local search/tool execution or history injection.

Native response.failed carries top-level error.message and may omit response/ID. response.completed may contain a partial or absent snapshot. Both are original protocol outcomes. Full JSON retains its reported native status, including failed, incomplete, queued and cancelled. Strictly increasing int64 sequences and any provided original response IDs belong to known native events; unknown business event fields are not interpreted as lifecycle. No terminal, output, response ID or status is manufactured. An optional actual DONE follows a semantic terminal and cannot replace it. Native endings and following metadata remain buffered through EOF, length/UTF-8 checks, all owned-resource closure and final cancellation; late failures discard that tail.

Positive byte/tail limits and named client enter implementation identity. Cache, coordinator and HTTP factory remain borrowed; call resources are owned. Generation is a single exchange with no retry, background polling, downloads or billing calculation. See the [supplier initialization, support matrix, limits and live status](../src/Asgard.Loki.LLM.Perplexity/README.md).

### Native Perplexity Sonar Chat

PerplexitySonarProvider belongs to the existing LLM.Perplexity package and implements IChatCompletionsAdapter with explicit Chat-only protocol and independent ApiKey support. Responses and Sonar retain separate supplier-owned state machines; their common request freezer and strict JSON boundary are private to this supplier. No supplier-peer reference, new core protocol or cross-capability business coordinator is introduced.

```mermaid
classDiagram
IChatCompletionsAdapter <|.. PerplexitySonarProvider
ChatCompletionsClient --> PerplexitySonarProvider : complete bound target
PerplexitySonarProvider --> PerplexitySonarOptions : explicit endpoint / local limits
PerplexitySonarOptions --> PerplexitySonarEndpoint : ChatCompletions or SonarV1
PerplexitySonarProvider --> PerplexityCall : frozen messages / selected Bearer
PerplexitySonarProvider --> PerplexitySonarState : choice / native global end / metadata
PerplexitySonarProvider --> SseReader : strict bounded framing only
PerplexitySonarProvider --> HttpBodyReader : strict bounded raw bytes only
PerplexitySonarProvider --> ChatCompletionEvent : original JSON / transport identity
```

The complete root appends chat/completions by default or explicit v1/sonar. Endpoint selection, named client and positive local limits enter implementation identity; no hostname/model inference or silent path migration occurs. Native messages, cumulative snapshots/deltas, reasoning_steps, tool associations, native schema/regex/search settings, citations and unknown exact values remain unchanged apart from selected model and method stream. Complete JSON keeps original PENDING/COMPLETED data without background work.

Native message/info/end_of_stream are distinct from unknown business metadata. End_of_stream supplies a global terminal; actual DONE is a control terminal after observed native data. Otherwise EOF requires original finishes for all observed choices. Bounded exact int64 associations allow sparse indices and unfinished choices after another ends, without merging arguments or renumbering tools. Ended choices cannot regenerate; a global final message snapshot may retain the same original finish. Native info/unknown tails stay raw. From the first ending, delivery waits for actual EOF, complete resource closure and final cancellation. No finish, message, ID, end_of_stream or DONE is fabricated.

Both Perplexity providers recognize explicit SSE event:error before interpreting JSON or DONE. Original UTF-8 error data becomes LlmUpstreamException with actual status/media, including non-JSON text and text equal to a control marker. Late connection errors discard buffered endings. Shared Infrastructure still contains only pure IO; supplier state/error semantics stay here. See the [supplier support matrix, initialization, limits and live status](../src/Asgard.Loki.LLM.Perplexity/README.md).

### Explicit xAI native Chat and Responses

Existing OpenAiLlmProvider implements the explicit xAI Chat/Responses profiles against a complete selected v1 root/model/credential. Native JSON/SSE, opaque reasoning/server-tool replay, original function result order/call IDs, native schema/search/reasoning settings and usage stay in the existing raw contracts. No package, public interface, core protocol, provider-peer dependency or cross-capability coordinator is introduced.

```mermaid
classDiagram
LlmOptions --> "Explicit xAI target" : complete root / actual model / credential / protocol
"Explicit xAI target" --> OpenAiLlmProvider : original Chat or Responses
OpenAiLlmProvider --> OpenAiHttpStreamState : native terminal / exact known generation
OpenAiLlmProvider --> ChatCompletionEvent : original Chat data / transport identity
OpenAiLlmProvider --> ResponseEvent : original response / encrypted items / usage
OpenAiLlmProvider --> SseReader : strict bounded framing only
```

The SDK does not infer a model from suffixes, inject search, rewrite token/reasoning settings, supply store/include defaults, retrieve history or normalize native usage/billing. Nested and native flat reasoning alternatives remain caller data. Stored continuation uses explicit store/previous_response_id and the existing response-ownership binding; stateless calls send their complete native input without local history. Returned media references and encrypted data remain opaque and are not fetched, decrypted or executed.

The exact known response.image_generation_call.in_progress/generating/completed event names share the existing Responses generation-after-terminal guard, alongside reasoning/function/search events. This is native lifecycle validation, not a local image/tool operation. Unknown similar prefixes/business IDs remain raw. First native failed/error events, incomplete outcomes and complete payloads retain their existing protocol contracts; late native/IO/cancellation failures discard buffered endings. Complete target/client/policy/version Session affinity, ownership and EOF/closure rules remain unchanged. See the [native support matrix, initialization, limits and live status](../src/Asgard.Loki.LLM.OpenAI/README.md#explicit-xai-native-chat-and-responses).

### Explicit SiliconFlow native Chat, Prefix and FIM

Existing OpenAiLlmProvider handles a selected SiliconFlow complete root/model/credential with a ChatCompletions-only target. Native prefix-only and FIM use that same Chat endpoint with original root prefix/suffix and caller-supplied messages. No new supplier package, public protocol/interface, text endpoint or cross-capability dependency is introduced.

```mermaid
classDiagram
LlmOptions --> "SiliconFlow Chat target" : complete root / actual model / independent Key
"SiliconFlow Chat target" --> OpenAiLlmProvider : native Chat JSON / SSE
ChatCompletionRequest --> OpenAiLlmProvider : full messages / native parameters
OpenAiLlmProvider --> ChatCompletion : original output / reasoning / tools / usage
OpenAiLlmProvider --> ChatCompletionEvent : original delta / transport metadata
OpenAiLlmProvider --> OpenAiHttpStreamState : actual DONE / identity / buffered tail
```

Original reasoning_content, thinking controls, function IDs/arguments/reverse outputs, schema settings, media URL/frame containers, prefix/suffix whitespace, native usage and unknown exact values remain raw. The SDK does not fabricate empty user messages, combine FIM code, invert flags, normalize effort, rename token fields, fetch media, execute tools or calculate billing. Source/method stream and selected actual model remain explicit; no hostname/model inference, Responses or Messages path is silently added.

Native JSON/SSE and original HTTP code/message/data errors keep the existing contracts. Actual DONE, full EOF, owned-resource closure and final cancellation govern ending delivery; a native length reason and incomplete JSON text are not repaired. Complete Session identity and borrowed cache/coordinator/factory ownership remain unchanged. See the [supplier support matrix, initialization, limits and live status](../src/Asgard.Loki.LLM.OpenAI/README.md#explicit-siliconflow-native-chat-prefix-and-fim).

### Explicit Baidu Qianfan v2 native Chat

The existing OpenAiLlmProvider handles an explicitly selected complete v2 root, actual model and independent native API Key. Its target declares ChatCompletions only. Optional appid is a fixed application-owned named-client default; semantic app-context changes require a different client name or target Version to maintain Session affinity. No new supplier package, public protocol or capability dependency is introduced.

```plantuml
@startuml
LlmOptions --> "Baidu v2 Chat target" : root / actual model / opaque Key / Version
"Baidu v2 Chat target" --> OpenAiLlmProvider : native Chat JSON / SSE
OpenAiLlmProvider --> IHttpClientFactory : explicit named client
IHttpClientFactory --> "Caller HTTP configuration" : optional appid default header
OpenAiLlmProvider --> "Native original data" : tools / reasoning / search / filter / usage
@enduml
```

Search, safety, thinking, schema and token settings stay caller-supplied at their original positions. Native filtering metadata is data, not SDK policy execution. The SDK neither parses compound credentials nor strips model suffixes or injects search. Actual DONE, source EOF, owned-resource closure and final cancellation gate stream endings. Existing complete-target binding, limits and borrowed cache/coordinator/factory ownership apply. See the [support matrix, initialization, limits and live status](../src/Asgard.Loki.LLM.OpenAI/README.md#explicit-baidu-qianfan-v2-native-chat).

### Explicit Zhipu v4 native protocol targets

Native Chat, Responses and Messages are separate complete targets with caller-selected root/model/Key/protocol. Existing adapters are reused without new supplier packages, public interfaces or supplier-peer references. Native reasoning object shape, tool associations, search/filter metadata and usage stay complete. No gateway sampling clamp, data-URI stripping, token-limit merge or field filtering is applied.

```plantuml
@startuml
LlmOptions --> "Zhipu Chat target" : /api/paas/v4/ + ChatCompletions
LlmOptions --> "Zhipu Responses target" : /api/v1/ + Responses
LlmOptions --> "Zhipu Messages target" : /api/anthropic/v1/ + ClaudeMessages
"Zhipu Chat target" --> OpenAiLlmProvider : native JSON / SSE + actual DONE
"Zhipu Responses target" --> OpenAiLlmProvider : native JSON / SSE + response terminal
"Zhipu Messages target" --> AnthropicLlmProvider : explicit authentication / message_stop
@enduml
```

Existing raw JSON error exceptions, original native failed/incomplete stream snapshots, bounded endings, EOF/closure/final cancellation, complete Session identity and borrowed dependencies remain unchanged. Targets never infer Coding Plan or model support. See the [Chat/Responses matrix and initialization](../src/Asgard.Loki.LLM.OpenAI/README.md#explicit-zhipu-v4-native-chat-and-responses) and [Messages matrix and initialization](../src/Asgard.Loki.LLM.Anthropic/README.md#explicit-zhipu-v4-native-messages) for protocol-specific limits and live status.

### Explicit compatible native service targets

OpenRouter, Xinference and configured Submodel operations reuse OpenAiLlmProvider. Every operation selects a complete root, actual model, independent Key, provider ID, named client and native protocol. Native Chat, Responses and legacy text stay separate; generic adapter methods never establish support for an upstream endpoint. No new production project, public API or capability dependency is introduced.

```plantuml
@startuml
LlmOptions --> "Selected compatible target" : root / actual model / Key / protocol / Version
"Selected compatible target" --> OpenAiLlmProvider : native Chat / Responses / text
OpenAiLlmProvider --> IHttpClientFactory : explicit named client
IHttpClientFactory --> "Caller configuration" : optional native attribution headers
OpenAiLlmProvider --> "Original native events" : reasoning / tools / text / usage / errors
@enduml
```

OpenRouter's finish-bearing usage frame repeats native finish metadata and remains a distinct original frame. Actual DONE and Responses controls retain their own validation and EOF/closure/cancellation gates. Native stateless Responses rejection inputs are preserved after existing response-ID affinity checks; no hidden history is kept. Semantic header changes participate through caller-updated client name or target Version. Existing limits, complete Session binding and borrowed infrastructure ownership remain unchanged. See the [support matrix, initialization, limits and live status](../src/Asgard.Loki.LLM.OpenAI/README.md#explicit-openrouter-xinference-and-submodel-profiles).

### Native API-Key alpha/search client

Asgard.Loki.LLM.NewAPI references only LLM, Infrastructure and standard HTTP factory support. NewApiSearchClient is a single-call native API-Key client for a configured existing New API/Sub2API upstream. It is separate from Codex external-account authentication and does not reference OpenAI or another supplier package. Existing provider packages retain ordinary Chat/Responses/compact/Messages/Gemini calls; this package supplies the distinct alpha/search authentication and raw HTTP contract.

```plantuml
@startuml
NewApiSearchClient --> NewApiSearchOptions : complete root / actual model / client / version / limits
NewApiSearchClient --> LlmCredential : explicit ApiKey identity
NewApiSearchClient --> NewApiSearchInput : strict frozen native request + owned model
NewApiSearchClient --> IHttpClientFactory : borrowed named factory
NewApiSearchClient --> HttpBodyReader : bounded original bytes / actual EOF
NewApiSearchClient --> NewApiSearchResult : status / media type / independent original body
NewApiSearchResult --> NewApiSearchMetadata : fixed target / actual model / credential reference
@enduml
```

The configured target owns model and rejects root model parameters/case aliases; caller native id/stream/query and unknown fields remain original. Model selection is explicit initialization, without a routing alias, default model, target rotation or hidden Session/history. Body snapshots precede factory creation; absolute endpoint, Host and selected Bearer identity override unrelated client defaults. Semantic HTTP pipeline configuration remains caller-owned.

Native alpha/search returns an opaque complete HTTP window. JSON/text/binary/empty/SSE responses and 2xx business-error-shaped data are not parsed into a model terminal, result schema, usage or task state. Non-2xx failures preserve actual status and complete raw bytes/content type in LlmUpstreamException. Request/response byte budgets, declared-length consistency, actual EOF, all owned resource closures and final cancellation precede delivery. Factory is borrowed; each call owns its message/content/client/response/body stream. No local search, retrieval workflow, tool execution, gateway hosting/admin, billing, polling or model catalog is introduced. See the [support matrix, initialization, limits and real-test status](../src/Asgard.Loki.LLM.NewAPI/README.md).

### Bounded Gemini native HTTP and ending delivery

GoogleLlmProvider keeps its existing constructor and adds an explicit GoogleHttpOptions overload. Options define request/body bytes, ending-tail events and candidate association counts. The implementation has a versioned Session binding containing the selected named client and frozen policies. It references only LLM, Infrastructure and standard HTTP support; native state/auth/result semantics remain in Google.

```plantuml
@startuml
GoogleLlmProvider --> GoogleHttpOptions : frozen byte / tail / candidate policies
GoogleLlmProvider --> GoogleHttpJson : strict original JSON snapshot
GoogleLlmProvider --> GoogleStreamState : native response / candidate identities
GoogleLlmProvider --> HttpBodyReader : bounded JSON / original error bytes / actual EOF
GoogleLlmProvider --> SseReader : strict UTF-8 / bounded whole stream / declared length
GoogleStreamState --> "Bounded ending tail" : first candidate finish / global failure
"Bounded ending tail" --> GeminiContentEvent : only after EOF + owned closure + final cancellation
@enduml
```

Native responseId/modelVersion identity is distinct from unknown business type metadata. Every observed candidate needs a native finish unless a native global error/block occurs. No candidate, index, signature, tool association, STOP or DONE is synthesized. Native late failures withdraw buffered endings and preserve raw payload/status/media in LlmUpstreamException through the conversion decorator. HTTP JSON/SSE errors never pass through lossy text decoding. Early exit releases current owned HTTP resources only. Cache/coordinator/factory remain borrowed; no local tool execution, model catalog, gateway business layer or retry is added. See the [support matrix, initialization, limits and real-test status](../src/Asgard.Loki.LLM.Google/README.md).

### Explicit native upstream protocol configurations

Existing New API/Sub2API-compatible upstream calls reuse the provider implementing the selected native protocol. Complete roots, actual models, independent Keys, explicit protocol/feature grants, named clients and versions remain target configuration. OpenAiLlmProvider handles Chat/Responses/text/compact, AnthropicLlmProvider handles Messages, and GoogleLlmProvider handles Gemini. Native API-Key alpha/search alone uses the independent NewAPI client. No supplier-peer dependency, new general business coordinator or gateway host is added.

```plantuml
@startuml
LlmOptions --> "Explicit native target" : root / model / Key / protocol / version
"Explicit native target" --> OpenAiLlmProvider : Chat / Responses / text / granted compact
"Explicit native target" --> AnthropicLlmProvider : Messages / explicit native authentication
"Explicit native target" --> GoogleLlmProvider : Gemini / native model path
"Fixed native search target" --> NewApiSearchClient : API-Key alpha/search only
@enduml
```

Every original history, tool association, encrypted/signature item and unknown setting remains in its own native body/result. Protocol conversion is an explicit separate decorator, not endpoint detection. Compact IDs never become generation continuation bindings; compact rejects stream and requires its explicit target feature. Native controls, EOF/owned closure/final cancellation, bounded endings and complete Session affinity remain provider-owned. See the linked supplier support matrices, initialization, limits and live status in the root README. These are offline compatibility checks, not proof of hosted service/model/setting acceptance.

### Explicit inference deployment presets

Configured vLLM/SGLang Chat, text and Responses reuse OpenAiLlmProvider; native Messages uses AnthropicLlmProvider in explicit Bearer mode. Complete API roots include the chosen proxy prefix and `/v1/`; actual served model, credential identity, native protocol, named client, policies and target version remain part of the existing complete binding. Gemini/compact and anonymous access are not inferred from the deployment name. Existing separate Embedding and SGLang Rerank packages keep their own capability contracts.

```plantuml
@startuml
"Explicit inference LlmTarget" --> OpenAiLlmProvider : native Chat / text / Responses
"Explicit inference LlmTarget" --> AnthropicLlmProvider : native Messages / explicit Bearer
OpenAiLlmProvider --> LLM : own capability only
AnthropicLlmProvider --> LLM : own capability only
OpenAiLlmProvider --> Infrastructure : transport primitives only
AnthropicLlmProvider --> Infrastructure : transport primitives only
@enduml
```

No deployment controller, model catalog, route administration or supplier wrapper is added. Native fields, exact values, encrypted items and tool associations remain in their original protocol windows. Native ending gates and owned-resource closure remain provider-owned; cache/coordinator/factory remain borrowed. The supplier READMEs document explicit initialization, supported operations, limits and offline-only validation status.

### Explicit OpenAI native HTTP transport configuration

OpenAiHttpOptions adds an optional Transport snapshot owned by OpenAiLlmProvider. OpenAiHttpTransportOptions describes only relative native operation paths/fixed queries and one explicit Bearer/Header/Query/None credential placement. Server/root and actual model remain in LlmTarget; credential identity remains in LlmCredential. None requires explicit Anonymous support through ILlmCredentialSupport, which the existing Conversion decorator delegates. No shared capability business coordinator or supplier-peer reference is introduced.

```plantuml
@startuml
OpenAiLlmProvider --> OpenAiHttpOptions : frozen HTTP policies
OpenAiHttpOptions --> OpenAiHttpTransportOptions : optional paths / auth formatting, no Key
OpenAiLlmProvider ..|> ILlmCredentialSupport : explicit API Key or Anonymous HTTP
OpenAiLlmProvider --> OpenAiConfiguredHttpCall : immutable URI / Host / body / selected credential
OpenAiConfiguredHttpCall --> LlmTarget : complete server root
OpenAiConfiguredHttpCall --> LlmCredential : selected Key or explicit Anonymous
OpenAiConfiguredHttpCall --> OpenAiConfiguredHttpEndpoint : relative path / fixed-query validation
OpenAiLlmProvider --> OpenAiHttpTransport : existing native JSON / SSE lifecycle
@enduml
```

All five native HTTP operations (Chat/Responses/compact/text/Moderations) honor the selected transport configuration and retain separate native request/result validation. Explicit policy includes stricter actual wire identity checks, raw binary HTTP errors, unselected default-auth rejection and final resource/cancellation gates. Session identity includes all frozen operation/auth policies; nullable omission preserves the old default binding bytes. Request/response/stream closures remain call-owned; factory/cache/coordinator remain borrowed. WebSocket/Realtime and Codex external-account authentication retain separate contracts. No incoming route matching, URL/body programming engine, management API, retry, credential discovery or model suffix repair is added. Support, initialization, limits and offline-only validation are in the supplier README.

### Explicit native Messages transport configuration

AnthropicHttpOptions keeps Authentication as the sole selector and extends AnthropicAuthentication with None/Header/Query while preserving original ApiKey/Bearer numeric values. Optional AnthropicHttpTransportOptions describes only one native Messages relative operation path/fixed query and non-secret credential formatting. The provider remains independent of other suppliers; its private URI/auth request helpers contain no shared model coordinator or conversion engine.

```plantuml
@startuml
AnthropicLlmProvider --> AnthropicHttpOptions : frozen native policies / sole authentication selector
AnthropicHttpOptions --> AnthropicHttpTransportOptions : optional relative Messages path / auth formatting
AnthropicLlmProvider ..|> ILlmCredentialSupport : explicit API Key or Anonymous
AnthropicLlmProvider --> AnthropicConfiguredHttpCall : immutable native URI / Host / body / version / auth
AnthropicConfiguredHttpCall --> LlmTarget : selected complete server root
AnthropicConfiguredHttpCall --> LlmCredential : selected API Key or explicit Anonymous
AnthropicConfiguredHttpCall --> AnthropicConfiguredHttpEndpoint : strict same-origin operation / query validation
AnthropicLlmProvider --> AnthropicStreamState : original Messages blocks / tools / native terminal
@enduml
```

Default nullable omission preserves original binding bytes; explicit path/auth/client/version/policy changes invalidate complete Sessions normally. None can use the original operation without a path override but requires an explicit Anonymous identity. Header/Query require a named location; credentials are never stored in transport options. Actual wire identity, raw error bytes/status/media, owned resource closure and final cancellation gates remain native provider responsibilities. The existing Conversion decorator delegates kind support and binds the native implementation without a supplier-peer dependency. No incoming routing, gateway management, retries or hidden history is introduced. See the supplier support matrix, initialization, limits and offline validation status.

### Explicit native Gemini model and authentication transport

GoogleHttpOptions adds an Authentication selector omitted at default ApiKey and an optional GoogleHttpTransportOptions snapshot omitted at null. Default four-policy binding bytes remain identical. Separate GenerateContentPath/StreamGenerateContentPath values each carry one known native {model} path position, filled with the escaped actual target model once. Explicit static endpoints instead require FixedUpstreamModel matching the actual target; both paths must then omit the model position. No general route/template interpreter or hidden server/model selection is introduced.

```plantuml
@startuml
GoogleLlmProvider --> GoogleHttpOptions : frozen native budgets / sole authentication selector
GoogleHttpOptions --> GoogleHttpTransportOptions : two relative paths / optional fixed-model declaration / auth formatting
GoogleLlmProvider ..|> ILlmCredentialSupport : explicit API Key or Anonymous
GoogleLlmProvider --> GoogleConfiguredHttpCall : immutable URI / Host / native body / selected auth
GoogleConfiguredHttpCall --> GoogleConfiguredHttpEndpoint : validate model position / same-origin paths / fixed queries
GoogleConfiguredHttpCall --> LlmTarget : complete server / actual model
GoogleConfiguredHttpCall --> LlmCredential : selected identity, no Key in options
GoogleLlmProvider --> GoogleStreamState : native candidates / response identity / terminal gates
@enduml
```

Configured URI/auth/body/Host/Accept identity is checked before send, across native frames and after owned closure. Fixed declarations, both paths, auth formatting, client and policies participate in the existing complete Session binding. Native JSON, tool/signature/history, sparse candidate indices, unknown metadata and raw error status/media/bytes remain Google-owned. EOF/length/owned closure/final cancellation precede held terminal delivery. Cache/coordinator/factory remain borrowed. The existing Conversion decorator delegates credential support and binds the selected native implementation; no production supplier-peer edge is added. See the supplier README for initialization, support, limits and offline-only validation status.

### Explicit single-call native search transport

NewApiSearchOptions adds one Authentication selector (default Bearer omitted) and optional frozen NewApiSearchTransportOptions. The native client keeps its complete fixed root/model/credential/client/version and resource budgets, with a single relative SearchPath/fixed query and non-secret credential formatting. None requires explicit Anonymous; all other modes require API-Key identity. No generation provider, Session, response-chain ownership or native SSE state is inferred.

```plantuml
@startuml
NewApiSearchClient --> NewApiSearchOptions : immutable complete native target
NewApiSearchOptions --> NewApiSearchTransportOptions : optional single operation / non-secret auth formatting
NewApiSearchClient --> LlmCredential : selected API Key or explicit Anonymous
NewApiSearchClient --> NewApiSearchConfiguredCall : frozen actual URI / Host / auth / original body
NewApiSearchConfiguredCall --> NewApiSearchConfiguredEndpoint : same-origin relative operation / query validation
NewApiSearchClient --> HttpBodyReader : bounded original bytes / real EOF
NewApiSearchClient --> NewApiSearchResult : original status / media / defensive body
NewApiSearchResult --> NewApiSearchMetadata : no Key; optional non-secret configuration snapshot
@enduml
```

Configured calls verify actual method/URI/Host/auth/content and final resource closure/cancellation. Returned operation Endpoint excludes SDK-injected authentication query values; metadata extensions are omitted for original default calls. Native response bytes are never redacted or interpreted into results/terminals/usage. The package still references only LLM, Infrastructure and standard HTTP support; factories remain borrowed. No incoming route engine, gateway administration, credential discovery, tool/search orchestration, retry or background flow is introduced. See the supplier support matrix, initialization, limits and offline verification status.
