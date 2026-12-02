using System.Text.Json;
using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;
using static Asgard.Loki.LLM.Anthropic.Tests.AnthropicHttpFixture;

namespace Asgard.Loki.LLM.Anthropic.Tests;

/// <summary>验证原生零输出缓存预热的完整请求、用量及禁止的生成选项。</summary>
public sealed class ClaudeCachePrewarmTests
{
    private const string Warmup = """
        {"model":"public","max_tokens":0,"thinking":{"type":"adaptive"},"output_config":{"effort":"high"},
         "system":[{"type":"text","text":"shared prefix","cache_control":{"type":"ephemeral"}}],
         "messages":[{"role":"user","content":"warmup"}]}
        """;

    /// <summary>两个 API 版本均可将预热请求发送给支持它的原生端点，保留空内容和缓存用量。</summary>
    [Theory]
    [InlineData("2023-06-01")]
    [InlineData("2026-10-21")]
    public async Task Complete_ZeroBudgetPreservesCacheControlsAndUsage(string version)
    {
        var expected = JsonNode.Parse(Warmup)!.AsObject();
        expected["model"] = "actual-claude";
        expected["stream"] = false;
        const string response = """
            {"id":"msg_prewarm","type":"message","content":[],"stop_reason":"max_tokens",
             "usage":{"input_tokens":3,"output_tokens":0,"cache_creation_input_tokens":5120}}
            """;
        using var handler = new StubHttpHandler(async (http, token) =>
        {
            Assert.Equal(version, Assert.Single(http.Headers.GetValues("anthropic-version")));
            Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(await http.Content!.ReadAsStringAsync(token))));
            return Reply(new MemoryStream(Bytes(response)), false);
        });
        await using var sdk = Build(new AnthropicLlmProvider(new AnthropicHttpFactory(handler), apiVersion: version));
        var request = JsonSerializer.Deserialize<ClaudeMessageRequest>(Warmup)!;
        var actual = await sdk.LLM.ClaudeMessages.CreateAsync(request, new() { SessionId = "warmup" }, TestContext.Current.CancellationToken);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(response), JsonNode.Parse(actual.Data.GetRawText())));
        Assert.Equal(1, handler.Calls);
    }

    /// <summary>预热冲突在适配器发包前报错，不静默修改原始设置。</summary>
    [Theory]
    [InlineData("""{"thinking":{"type":"enabled","budget_tokens":1024}}""")]
    [InlineData("""{"output_config":{"format":{"type":"json_schema","schema":{"type":"object"}}}}""")]
    [InlineData("""{"tool_choice":{"type":"tool","name":"named"}}""")]
    [InlineData("""{"tool_choice":{"type":"any"}}""")]
    [InlineData("""{"compaction":{"type":"summarize"}}""")]
    [InlineData("""{"stream":true}""")]
    public async Task Prewarm_RejectsOptionsRequiringOutput(string json)
    {
        var payload = JsonNode.Parse(json)!.AsObject();
        payload["max_tokens"] = 0;
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException());
        var provider = new AnthropicLlmProvider(new AnthropicHttpFactory(handler));
        await Assert.ThrowsAsync<ArgumentException>(() => provider.CreateAsync(payload, Context(provider), TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>流式调用仍要求正数，同步调用仍拒绝负数。</summary>
    [Fact]
    public async Task InvalidPublicBudget_FailsBeforeHttp()
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException());
        await using var sdk = Build(new AnthropicLlmProvider(new AnthropicHttpFactory(handler)));
        var request = JsonSerializer.Deserialize<ClaudeMessageRequest>(Warmup)!;
        var call = new LlmCallOptions { SessionId = "invalid" };
        var token = TestContext.Current.CancellationToken;
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sdk.LLM.ClaudeMessages.CreateAsync(request with { MaxTokens = -1 }, call, token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
        {
            await foreach (var item in sdk.LLM.ClaudeMessages.StreamAsync(request, call, token))
                Assert.Fail($"意外收到事件 {item.Type}");
        });
        Assert.Equal(0, handler.Calls);
    }
}
