using System.Text.Json;

namespace Asgard.Loki.Image.OpenAI.Internal;

/// <summary>校验文档明确排斥的 SVG/GIF 参数组合，不推断目标模型或改写原生参数。</summary>
internal static class OpenAiImageOutputOptions
{
    private static readonly JsonElement SingleImage = JsonSerializer.SerializeToElement(1);

    /// <summary>读取显式 JSON 格式；保留省略及 null 的原生默认语义。</summary>
    internal static void ValidateJson(IReadOnlyDictionary<string, JsonElement> fields, bool streaming, bool edit, bool mask = false)
    {
        var format = fields.TryGetValue("output_format", out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
        var transparent = fields.TryGetValue("background", out var background) && background.ValueKind == JsonValueKind.String
            && background.GetString() == "transparent";
        bool Has(string name) => fields.TryGetValue(name, out var field) && field.ValueKind != JsonValueKind.Null;
        Validate(format, streaming, edit, mask, Has,
            format != "svg" || !Has("n") || JsonElement.DeepEquals(fields["n"], SingleImage), transparent);
    }

    /// <summary>表单编辑遵循与 JSON 相同的格式限制；不读取上传或解释未知表单字段。</summary>
    internal static void ValidateMultipart(IReadOnlyList<ImageMultipartField> fields, bool streaming, bool mask)
    {
        var format = fields.FirstOrDefault(field => field.Name == "output_format")?.Value;
        var transparent = fields.Any(field => field is { Name: "background", Value: "transparent" });
        Validate(format, streaming, edit: true, mask, name => fields.Any(field => field.Name == name), single: true, transparent);
    }

    /// <summary>已知不支持的组合在创建 HTTP 客户端前失败。</summary>
    private static void Validate(string? format, bool streaming, bool edit, bool mask, Func<string, bool> has, bool single, bool transparent)
    {
        if (format == "svg" && edit) throw new NotSupportedException("OpenAI SVG 输出仅支持生成，不支持编辑。");
        if (format is "svg" or "gif")
        {
            if (streaming) throw new NotSupportedException("OpenAI SVG/GIF 输出需要非流式调用。");
            if (has("partial_images") || has("output_compression"))
                throw new ArgumentException("OpenAI SVG/GIF 输出不支持 partial_images 或 output_compression。");
            if (format == "svg" && (!single || has("prompt_rewriter")))
                throw new ArgumentException("OpenAI SVG 只支持 n=1，且不支持 prompt_rewriter。");
            if (format == "gif" && mask) throw new ArgumentException("OpenAI GIF 编辑不支持 mask。");
        }
        if (format != "gif" && (has("frame_count") || has("frame_duration_ms")))
            throw new ArgumentException("OpenAI 帧参数仅适用于 GIF 输出。");
        if (format != "svg" && has("svg"))
            throw new ArgumentException("OpenAI svg 参数仅适用于 SVG 输出。");
        if (transparent && format is "jpeg" or "gif" or "svg")
            throw new ArgumentException("OpenAI transparent 背景需要 PNG 或 WebP 输出。");
    }
}
