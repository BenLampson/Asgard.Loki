using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>Claude 按需压缩有独立的操作语义，普通字段损耗许可不能改变调用目的。</summary>
public sealed class ClaudeOnDemandCompactionTests
{
    /// <summary>四种跨协议目标都拒绝压缩操作，空配置则与未提供配置等价。</summary>
    [Theory]
    [InlineData(LlmProtocol.ChatCompletions)]
    [InlineData(LlmProtocol.Responses)]
    [InlineData(LlmProtocol.Gemini)]
    [InlineData(LlmProtocol.BedrockConverse)]
    public void CrossProtocol_RequiresNativeCompaction(LlmProtocol target)
    {
        var request = Request();
        foreach (var allowLoss in new[] { false, true })
        {
            var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
                request, LlmProtocol.ClaudeMessages, target, new() { AllowLoss = allowLoss }));
            Assert.Contains(error.Diagnostics, d => d.Code == "compaction_not_representable" && d.Path == "$.compaction");
        }
        request.Remove("compaction");
        var ordinary = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, target);
        request["compaction"] = null;
        var explicitNull = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, target);
        Assert.Equal(ordinary.Data.GetRawText(), explicitNull.Data.GetRawText());
        Assert.Empty(explicitNull.Diagnostics);
    }

    /// <summary>同协议保持配置原文，跨协议完整或流式公共入口都在发出 HTTP 前拒绝。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PublicCall_RejectsBeforeDispatch(bool stream)
    {
        var request = Request();
        var native = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, LlmProtocol.ClaudeMessages);
        Assert.True(JsonNode.DeepEquals(request, JsonNode.Parse(native.Data.GetRawText())));
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("压缩请求不应发往此目标。"));
        await using var client = ConvertingProviderTests.Build(handler, LlmProtocol.ClaudeMessages, LlmProtocol.Responses,
            options: new() { AllowLoss = true });
        var error = stream
            ? await Assert.ThrowsAsync<LlmConversionException>(() => ConvertingProviderTests.StreamAsync(client, LlmProtocol.ClaudeMessages, request))
            : await Assert.ThrowsAsync<LlmConversionException>(() => ConvertingProviderTests.CompleteAsync(client, LlmProtocol.ClaudeMessages, request));
        Assert.Contains(error.Diagnostics, d => d.Code == "compaction_not_representable" && d.Path == "$.compaction");
        Assert.Equal(0, handler.Calls);
    }

    private static JsonObject Request() => JsonNode.Parse("""
        {"model":"public","messages":[{"role":"user","content":"Hello"}],"max_tokens":128,"compaction":{"type":"summarize"}}
        """)!.AsObject();
}
