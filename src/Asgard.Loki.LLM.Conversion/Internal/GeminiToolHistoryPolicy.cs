using System.Text.Json.Nodes;
using static Asgard.Loki.LLM.Conversion.Internal.ConversionJson;

namespace Asgard.Loki.LLM.Conversion.Internal;

/// <summary>还原 Responses 拆开的 Gemini 并行工具轮次，并检查显式声明的签名要求。</summary>
internal static class GeminiToolHistoryPolicy
{
    /// <summary>只合并可确定属于同一轮的连续部分；签名缺失时不构造替代值。</summary>
    internal static void Apply(JsonObject target, LlmProtocol source, LlmConversionTargetSettings? settings)
    {
        var contents = Array(target["contents"]);
        if (source is LlmProtocol.Responses or LlmProtocol.ChatCompletions)
            GroupToolTurns(contents, source);
        MatchParallelResults(contents);
        if (settings?.RequiresGeminiToolThoughtSignatures != true) return;

        for (var index = contents.Count - 1; index >= 0; index--)
        {
            var item = Object(contents[index]);
            var parts = Array(item["parts"]);
            var role = Text(item["role"]);
            if (role == "user" && parts.Any(part => !Object(part).ContainsKey("functionResponse"))) break;
            if (role == "model" && parts.Any(part => Object(part).ContainsKey("functionCall")))
                throw new LlmConversionException([new("gemini_tool_thought_signature_required", $"$.contents[{index}].parts",
                    "目标要求回放当前工具轮的原生思考签名；请用 Gemini 原生协议回传完整的签名部分。")]);
        }
    }

    /// <summary>合并相邻的模型工具调用及相邻的纯工具结果，不跨过普通用户消息或改变关联顺序。</summary>
    private static void GroupToolTurns(JsonArray contents, LlmProtocol source)
    {
        var turns = contents.ToArray();
        contents.Clear();
        var previousResults = false;
        foreach (var node in turns)
        {
            var current = Object(node);
            var role = Text(current["role"]);
            var parts = Array(current["parts"]);
            var isResults = role == "user" && All(parts, "functionResponse");
            if (contents.Count > 0 && contents[^1] is JsonObject previous && role == Text(previous["role"])
                && previous["parts"] is JsonArray priorParts &&
                (source == LlmProtocol.Responses && role == "model" && All(parts, "functionCall") ||
                 isResults && previousResults))
            {
                var items = parts.ToArray();
                parts.Clear();
                foreach (var part in items) priorParts.Add(part);
            }
            else contents.Add(current);
            previousResults = isResults;
        }
    }

    /// <summary>Gemini 在同一用户轮按调用顺序读取完整的并行结果；独立结果只按原始 ID 配对。</summary>
    private static void MatchParallelResults(JsonArray contents)
    {
        for (var index = 0; index < contents.Count; index++)
        {
            var parts = Array(contents[index]!["parts"]);
            var calls = parts.Select(part => part!["functionCall"]).OfType<JsonObject>().ToArray();
            if (calls.Length == 0) continue;
            if (index == contents.Count - 1) Reject(index);

            var reply = Object(contents[index + 1]);
            var results = Array(reply["parts"]);
            var responses = results.Where(part => part!["functionResponse"] is JsonObject).ToArray();
            if (Text(reply["role"]) != "user" || responses.Length != calls.Length) Reject(index + 1);
            var byId = responses.ToDictionary(part => Text(part!["functionResponse"]!["id"]), StringComparer.Ordinal);
            for (var offset = 0; offset < calls.Length; offset++)
            {
                if (!byId.TryGetValue(Text(calls[offset]["id"]), out var response)) Reject(index + 1);
                if (ReferenceEquals(response, responses[offset])) continue;
                if (results.Count != responses.Length) Reject(index + 1);
                results[offset] = response!.DeepClone();
            }
        }
    }

    /// <summary>不能跨普通轮次搬移工具数据或补造结果。</summary>
    private static void Reject(int index)
    {
        throw new LlmConversionException([new("tool_turn_order_not_representable", $"$.contents[{index}].parts",
            "Gemini 要求上一轮的工具调用与紧随其后的用户轮结果完整配对。")]);
    }

    /// <summary>空消息不能成为工具轮次的一部分。</summary>
    private static bool All(JsonArray parts, string field) => parts.Count != 0 && parts.All(part => Object(part).ContainsKey(field));
}
