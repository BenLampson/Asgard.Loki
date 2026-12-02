using System.Text.Json;
using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;
using static Asgard.Loki.LLM.Anthropic.Tests.AnthropicHttpFixture;

namespace Asgard.Loki.LLM.Anthropic.Tests;

/// <summary>验证 2026-10-21 Messages 的版本边界及新旧目标共享的原生传输。</summary>
public sealed class AnthropicApiVersionTests
{
    private const string Version = "2026-10-21";

    /// <summary>即使使用采样默认值、空值或嵌套检索结果，也不应向新版端点发送违规请求。</summary>
    [Theory]
    [InlineData("""{"temperature":1}""")]
    [InlineData("""{"top_p":1}""")]
    [InlineData("""{"top_k":null}""")]
    [InlineData("""{"messages":[{"role":"assistant","content":[{"type":"document"}]}]}""")]
    [InlineData("""{"messages":[{"role":"user","content":[{"type":"text","citations":[{}]}]}]}""")]
    [InlineData("""{"messages":[{"role":"user","content":[{"type":"search_result","content":[{"type":"text","citations":[{}]}]}]}]}""")]
    [InlineData("""{"messages":[{"role":"user","content":[{"type":"tool_result","content":[{"type":"search_result","content":[{"type":"text","citations":[{}]}]}]}]}]}""")]
    public async Task RemovedInputs_AreRejectedBeforeHttpOnlyForSelectedVersion(string json)
    {
        var payload = JsonNode.Parse(json)!.AsObject();
        using var handler = new StubHttpHandler(async (http, token) =>
        {
            Assert.Equal("2023-06-01", Assert.Single(http.Headers.GetValues("anthropic-version")));
            Assert.True(JsonNode.DeepEquals(payload, JsonNode.Parse(await http.Content!.ReadAsStringAsync(token))));
            return Reply(new MemoryStream(Bytes("""{"id":"legacy"}""")), false);
        });
        var factory = new AnthropicHttpFactory(handler);
        var current = new AnthropicLlmProvider(factory, apiVersion: Version);
        var token = TestContext.Current.CancellationToken;
        await Assert.ThrowsAsync<ArgumentException>(() => current.CreateAsync(payload, Context(current), token));
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await foreach (var item in current.StreamAsync(payload, Context(current), token))
                Assert.Fail($"意外收到事件 {item.Type}");
        });
        Assert.Empty(factory.Clients);

        var legacy = new AnthropicLlmProvider(factory);
        Assert.Equal("legacy", (await legacy.CreateAsync(payload, Context(legacy), token)).Id);
        Assert.Equal(1, handler.Calls);
        Assert.True(JsonNode.DeepEquals(payload, JsonNode.Parse(json)));
    }

    /// <summary>新版完整和流式请求保留允许的历史、文档引用开关、推理模式及原生扩展。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PublicClient_SendsVersionAndPreservesRoleSpecificBlocks(bool stream)
    {
        var request = JsonSerializer.Deserialize<ClaudeMessageRequest>("""
            {"model":"public","max_tokens":64,"thinking":{"type":"between_tools"},"output_config":{"effort":"high"},
             "tools":[{"type":"web_fetch_20260318","name":"web_fetch"}],
             "messages":[{"role":"user","content":[{"type":"document","source":{"type":"text","media_type":"text/plain","data":"source"},"citations":{"enabled":true}}]},
               {"role":"assistant","content":[{"type":"server_tool_use","name":"web_fetch","id":"srvtoolu_1","input":{"url":"https://example.com/page"}},
                 {"type":"web_fetch_tool_result","tool_use_id":"srvtoolu_1","content":{"type":"web_fetch_result","url":"https://example.com/page","retrieved_at":"2026-11-01T12:00:00Z",
                   "content":{"type":"document","source":{"type":"text","media_type":"text/plain","data":"article"}}}},
                 {"type":"text","text":"summary","citations":[{"type":"char_location","cited_text":"source","document_index":0,"document_title":null,"start_char_index":0,"end_char_index":6}]}]},
               {"role":"user","content":[{"type":"search_result","source":"test","title":"result","citations":{"enabled":true},"content":[{"type":"text","text":"next","citations":[]}]}]}]}
            """)!;
        var expected = JsonSerializer.SerializeToNode(request)!.AsObject();
        expected["model"] = "actual-claude";
        expected["stream"] = stream;
        using var handler = new StubHttpHandler(async (http, token) =>
        {
            Assert.Equal(Version, Assert.Single(http.Headers.GetValues("anthropic-version")));
            Assert.Equal("/custom/v1/messages", http.RequestUri!.AbsolutePath);
            Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(await http.Content!.ReadAsStringAsync(token))));
            return Reply(new MemoryStream(Bytes(stream ? Finished : """{"id":"msg","stop_reason":"end_turn"}""")), stream);
        });
        await using var sdk = Build(new AnthropicLlmProvider(new AnthropicHttpFactory(handler), apiVersion: Version));
        var call = new LlmCallOptions { SessionId = "modern" };
        var token = TestContext.Current.CancellationToken;
        if (stream)
        {
            List<string?> types = [];
            await foreach (var item in sdk.LLM.ClaudeMessages.StreamAsync(request, call, token)) types.Add(item.Type);
            Assert.Equal(["message_start", "message_delta", "message_stop"], types);
        }
        else
            Assert.Equal("msg", (await sdk.LLM.ClaudeMessages.CreateAsync(request, call, token)).Id);
        Assert.Equal("public", request.Model);
        Assert.Equal(1, handler.Calls);
    }

    /// <summary>线程由调用者显式创建，并使用上游消息 ID 和空消息数组恢复暂停的轮次。</summary>
    [Fact]
    public async Task BetaThread_ContinuesPausedTurnWithUpstreamMessageId()
    {
        const string beta = "message-threads-2026-08-12";
        var requests = new List<JsonObject>();
        using var handler = new StubHttpHandler(async (http, token) =>
        {
            Assert.Equal(beta, Assert.Single(http.Headers.GetValues("anthropic-beta")));
            Assert.Equal(Version, Assert.Single(http.Headers.GetValues("anthropic-version")));
            requests.Add(JsonNode.Parse(await http.Content!.ReadAsStringAsync(token))!.AsObject());
            return requests.Count == 1
                ? Reply(new MemoryStream(Bytes("""{"id":"msg_from_upstream","stop_reason":"pause_turn"}""")), false)
                : Reply(new MemoryStream(Bytes(Finished)), true);
        });
        var factory = new AnthropicHttpFactory(handler) { Defaults = client => client.DefaultRequestHeaders.Add("anthropic-beta", beta) };
        await using var sdk = Build(new AnthropicLlmProvider(factory, apiVersion: Version));
        var create = JsonSerializer.Deserialize<ClaudeMessageRequest>("""
            {"model":"public","max_tokens":64,"messages":[{"role":"user","content":"Start"}],"thread":{"type":"create"}}
            """)!;
        var call = new LlmCallOptions { SessionId = "local-session" };
        var token = TestContext.Current.CancellationToken;
        var first = await sdk.LLM.ClaudeMessages.CreateAsync(create, call, token);
        Assert.Equal("pause_turn", first.Data.GetProperty("stop_reason").GetString());
        var resume = create with
        {
            Messages = [],
            Parameters = new() { ["thread"] = JsonSerializer.SerializeToElement(new { type = "continue", previous_message_id = first.Id }) }
        };
        List<string?> types = [];
        await foreach (var item in sdk.LLM.ClaudeMessages.StreamAsync(resume, call, token)) types.Add(item.Type);
        Assert.Equal("message_stop", types[^1]);
        Assert.Equal(2, requests.Count);
        Assert.Equal("create", (string?)requests[0]["thread"]!["type"]);
        Assert.Empty(requests[1]["messages"]!.AsArray());
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"type":"continue","previous_message_id":"msg_from_upstream"}"""), requests[1]["thread"]));
    }
}
