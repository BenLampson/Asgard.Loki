using static Asgard.Loki.LLM.Conversion.Internal.ConversionJson;

namespace Asgard.Loki.LLM.Conversion.Internal;

/// <summary>只对显式禁止助手预填的转换目标处理尾部，不触碰原生调用或工具关联。</summary>
internal static class AssistantPrefillPolicy
{
    /// <summary>严格模式拒绝预填；允许损耗时也只可省略已有用户输入后的 Responses 纯文本尾部。</summary>
    internal static void Apply(ConversionDocument doc, LlmProtocol source, LlmProtocol target, LlmConversionOptions options)
    {
        if (options.TargetSettings?.SupportsAssistantPrefill != false
            || target is not (LlmProtocol.ClaudeMessages or LlmProtocol.Gemini)) return;

        var last = doc.Messages.FindLastIndex(IsConversationContent);
        if (last < 0 || doc.Messages[last].Role != "assistant") return;

        var lastInput = doc.Messages.FindLastIndex(last, message => message.Role is "user" or "tool" && message.Blocks.Count != 0);
        var path = source switch { LlmProtocol.Responses => "$.input", LlmProtocol.Gemini => "$.contents", _ => "$.messages" };
        var tail = doc.Messages.Skip(lastInput + 1).Where(IsConversationContent).ToArray();
        if (options.AllowLoss != true || source != LlmProtocol.Responses || lastInput < 0
            || tail.Any(message => message.Role != "assistant" || message.HasContentLoss || message.Blocks.Any(block => Text(block["type"]) != "text")))
            throw new LlmConversionException([new("assistant_prefill_not_supported", path,
                "目标不支持末尾助手预填；无法安全省略此尾部，请调整输入或使用支持预填的目标。")]);

        for (var index = last; index > lastInput; index--)
            if (IsConversationContent(doc.Messages[index])) doc.Messages.RemoveAt(index);
        doc.Diagnostics.Add(new("trailing_assistant_omitted", path, "按目标声明和调用者授权省略了末尾助手纯文本。"));
    }

    /// <summary>有原生内容损耗的消息即使没有留下通用块，也必须参与尾部检查。</summary>
    private static bool IsConversationContent(ConversionMessage message) =>
        message.Role is not ("system" or "developer") && (message.Blocks.Count != 0 || message.HasContentLoss);
}
