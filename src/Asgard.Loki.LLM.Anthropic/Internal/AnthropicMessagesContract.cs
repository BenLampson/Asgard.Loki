using System.Text.Json.Nodes;

namespace Asgard.Loki.LLM.Anthropic.Internal;

/// <summary>校验 Messages 已公布的版本差异与零输出契约，保留原始请求。</summary>
internal static class AnthropicMessagesContract
{
    /// <summary>仅按显式版本应用破坏性变更，不从地址或模型推断协议。</summary>
    internal static void Validate(JsonObject request, string version, bool stream)
    {
        if (request["max_tokens"] is JsonValue limit && JsonNode.DeepEquals(limit, 0))
        {
            if (stream || JsonNode.DeepEquals(request["stream"], true) || request["compaction"] is not null ||
                StringValue(request["thinking"] as JsonObject, "type") == "enabled" ||
                (request["output_config"] as JsonObject)?["format"] is not null ||
                StringValue(request["tool_choice"] as JsonObject, "type") is "any" or "tool")
                throw new ArgumentException("Claude max_tokens=0 预热只支持非流式调用，不能指定按需压缩、手动推理、结构化输出或强制工具。", nameof(request));
        }

        if (version != "2026-10-21") return;

        foreach (var property in request)
            if (property.Key is "temperature" or "top_p" or "top_k")
                throw new ArgumentException($"Claude API {version} 已移除 {property.Key}。", nameof(request));

        if (request["messages"] is not JsonArray messages) return;
        foreach (var message in messages.OfType<JsonObject>())
        {
            if (message["content"] is not JsonArray blocks) continue;
            switch (StringValue(message, "role"))
            {
                case "assistant" when blocks.OfType<JsonObject>().Any(block => StringValue(block, "type") == "document"):
                    throw new ArgumentException($"Claude API {version} 不允许在 assistant 消息中直接放置 document。", nameof(request));
                case "user":
                    foreach (var block in blocks.OfType<JsonObject>())
                    {
                        if (StringValue(block, "type") == "tool_result" && block["content"] is JsonArray result)
                            foreach (var child in result.OfType<JsonObject>()) ValidateUserBlock(child);
                        else
                            ValidateUserBlock(block);
                    }
                    break;
            }
        }
    }

    /// <summary>只检查文本和检索结果的文本子块，不检查工具参数、文档配置或未来块内容。</summary>
    private static void ValidateUserBlock(JsonObject block)
    {
        if (HasCitations(block) || (StringValue(block, "type") == "search_result" &&
            block["content"] is JsonArray text && text.OfType<JsonObject>().Any(HasCitations)))
            throw new ArgumentException("Claude API 2026-10-21 不允许在 user 文本块中提供非空 citations。");
    }

    /// <summary>文档与检索结果上的引用开关独立于文本的引用数组。</summary>
    private static bool HasCitations(JsonObject block) =>
        StringValue(block, "type") == "text" && block["citations"] is JsonArray { Count: > 0 };

    /// <summary>只识别协议中明确声明的字符串标记。</summary>
    private static string? StringValue(JsonObject? value, string key) =>
        value?[key] is JsonValue field && field.TryGetValue<string>(out var text) ? text : null;
}
