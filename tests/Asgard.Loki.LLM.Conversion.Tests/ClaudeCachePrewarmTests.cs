using System.Text.Json.Nodes;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>零输出预算表示 Claude 原生缓存预热，不具有跨协议生成语义。</summary>
public sealed class ClaudeCachePrewarmTests
{
    /// <summary>所有已实现的跨协议方向均拒绝执行缓存预热，包括允许普通字段损耗时。</summary>
    [Theory]
    [InlineData(LlmProtocol.ChatCompletions)]
    [InlineData(LlmProtocol.Responses)]
    [InlineData(LlmProtocol.Gemini)]
    [InlineData(LlmProtocol.BedrockConverse)]
    public void ZeroBudget_IsNativeOnly(LlmProtocol target)
    {
        var request = JsonNode.Parse("""
            {"model":"public","max_tokens":0,"messages":[{"role":"user","content":"Warm the cache."}]}
            """)!.AsObject();
        var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
            request, LlmProtocol.ClaudeMessages, target, new() { AllowLoss = true }));
        var diagnostic = Assert.Single(error.Diagnostics);
        Assert.Equal("cache_prewarm_not_representable", diagnostic.Code);
        Assert.Equal("$.max_tokens", diagnostic.Path);
        var native = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ClaudeMessages, LlmProtocol.ClaudeMessages);
        Assert.Equal(0, native.Data.GetProperty("max_tokens").GetInt32());
    }
}
