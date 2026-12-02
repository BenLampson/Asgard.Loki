using System.Text.Json.Nodes;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>原生线程历史由创建它的服务持有，转换不能静默降级为无状态请求。</summary>
public sealed class ClaudeThreadConversionTests
{
    /// <summary>原生复制保留线程，跨协议不能把线程创建或续接转换成独立生成。</summary>
    [Theory]
    [InlineData("""{"type":"create"}""", LlmProtocol.Responses)]
    [InlineData("""{"type":"continue","previous_message_id":"msg_previous"}""", LlmProtocol.ChatCompletions)]
    [InlineData("""{"type":"continue","previous_message_id":"msg_previous"}""", LlmProtocol.Gemini)]
    [InlineData("""{"type":"continue","previous_message_id":"msg_previous"}""", LlmProtocol.BedrockConverse)]
    public void CrossProtocol_FailsEvenWithLossConsent(string thread, LlmProtocol target)
    {
        var request = JsonNode.Parse("""{"model":"claude","max_tokens":64,"messages":[{"role":"user","content":"Continue"}]}""")!.AsObject();
        request["thread"] = JsonNode.Parse(thread);
        var options = new LlmConversionOptions { AllowLoss = true };
        var native = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, LlmProtocol.ClaudeMessages, options);
        Assert.True(JsonNode.DeepEquals(request, JsonNode.Parse(native.Data.GetRawText())));
        var error = Assert.Throws<LlmConversionException>(() =>
            LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, target, options));
        Assert.Contains(error.Diagnostics, d => d.Code == "unsupported_continuation" && d.Path == "$.thread");
    }
}
