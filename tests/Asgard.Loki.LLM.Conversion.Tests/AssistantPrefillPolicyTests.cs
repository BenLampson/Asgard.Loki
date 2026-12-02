using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>验证禁止预填的目标不会收到末尾助手文本，也不会丢失工具关联或原生历史。</summary>
public sealed class AssistantPrefillPolicyTests
{
    /// <summary>允许损耗时只省略纯文本尾部；已完成工具轮次保留，最终 HTTP 和诊断可观察。</summary>
    [Theory]
    [InlineData(LlmProtocol.ClaudeMessages)]
    [InlineData(LlmProtocol.Gemini)]
    public async Task ConsentedResponsesTail_ReachesHttpWithoutPrefill(LlmProtocol target)
    {
        using var handler = new StubHttpHandler(async (request, token) =>
        {
            var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(token))!;
            var messages = body[target == LlmProtocol.Gemini ? "contents" : "messages"]!.AsArray();
            Assert.Equal(target == LlmProtocol.Gemini ? 3 : 4, messages.Count);
            Assert.Equal("user", messages[^1]!["role"]!.GetValue<string>());
            Assert.DoesNotContain("prefill tail", body.ToJsonString());
            Assert.Contains("original tool result", messages[^1]!.ToJsonString());
            Assert.Contains("original_call", messages[^1]!.ToJsonString());
            if (target == LlmProtocol.Gemini)
                Assert.Equal("original tool result", messages[^1]!["parts"]![0]!["functionResponse"]!["response"]!["output"]!.GetValue<string>());
            Assert.Contains("earlier assistant", messages[1]!.ToJsonString());
            return new HttpResponseMessage(HttpStatusCode.OK)
            { Content = new StringContent(ConversionFixtures.Response(target).ToJsonString(), Encoding.UTF8, "application/json") };
        });
        var request = Request();
        var original = request.ToJsonString();
        await using var client = ConvertingProviderTests.Build(handler, LlmProtocol.Responses, target,
            options: new()
            {
                DefaultMaxTokens = 256, AllowLoss = true,
                TargetSettings = new() { SupportsAssistantPrefill = false, WrapGeminiToolOutputText = target == LlmProtocol.Gemini }
            });
        var result = await ConvertingProviderTests.CompleteAsync(client, LlmProtocol.Responses, request);
        Assert.Contains(result.Metadata.Conversion!.Diagnostics, diagnostic => diagnostic.Code == "trailing_assistant_omitted");
        Assert.Equal(original, request.ToJsonString());
        Assert.Equal(1, handler.Calls);
    }

    /// <summary>严格模式、尾部工具调用、缺少用户输入时都不能通过省略历史掩盖不支持。</summary>
    [Theory]
    [InlineData("strict")]
    [InlineData("tool")]
    [InlineData("no-user")]
    [InlineData("mixed-content")]
    [InlineData("unknown-content")]
    [InlineData("unknown-message-field")]
    public async Task UnsafePrefill_IsRejectedWithoutHttp(string kind)
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var request = Request();
        if (kind == "tool") request["input"]!.AsArray().Add(JsonNode.Parse("""{"type":"function_call","call_id":"another_call","name":"lookup","arguments":"{}"}"""));
        if (kind == "no-user") request["input"] = JsonNode.Parse("""[{"role":"assistant","content":"prefill tail"}]""");
        if (kind == "unknown-message-field") request["input"]!.AsArray()[^1]!["future_state"] = "opaque";
        if (kind is "mixed-content" or "unknown-content")
        {
            var content = request["input"]!.AsArray()[^1]!["content"]!.AsArray();
            if (kind == "unknown-content") content.Clear();
            content.Add(JsonNode.Parse("""{"type":"refusal","refusal":"declined"}"""));
        }
        await using var client = ConvertingProviderTests.Build(handler, LlmProtocol.Responses, LlmProtocol.ClaudeMessages,
            options: new() { DefaultMaxTokens = 256, AllowLoss = kind != "strict", TargetSettings = new() { SupportsAssistantPrefill = false } });
        var error = await Assert.ThrowsAsync<LlmConversionException>(() => ConvertingProviderTests.CompleteAsync(client, LlmProtocol.Responses, request));
        Assert.Equal("assistant_prefill_not_supported", Assert.Single(error.Diagnostics).Code);
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>同协议复制和未声明限制的旧目标保持原有预填行为。</summary>
    [Fact]
    public void DefaultAndNative_KeepAssistantTail()
    {
        var request = Request();
        var native = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.Responses, LlmProtocol.Responses,
            new() { TargetSettings = new() { SupportsAssistantPrefill = false } });
        var defaultTarget = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.Responses, LlmProtocol.ClaudeMessages,
            new() { DefaultMaxTokens = 256 });
        Assert.Contains("prefill tail", native.Data.GetRawText());
        Assert.Contains("prefill tail", defaultTarget.Data.GetRawText());
    }

    /// <summary>Gemini 原生输入的预填诊断指向实际 contents 列表。</summary>
    [Fact]
    public void GeminiModelPrefill_ReportsOriginalContentsPath()
    {
        var request = JsonNode.Parse("""
            {"model":"public","contents":[{"role":"user","parts":[{"text":"Hello"}]},{"role":"model","parts":[{"text":"Prefix"}]}]}
            """)!.AsObject();
        var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
            request, LlmProtocol.Gemini, LlmProtocol.ClaudeMessages,
            new() { AllowLoss = true, DefaultMaxTokens = 256, TargetSettings = new() { SupportsAssistantPrefill = false } }));
        Assert.Equal("$.contents", Assert.Single(error.Diagnostics).Path);
    }

    /// <summary>未启用文本封装时返回转换诊断，不泄露 JSON 解析异常或将普通结果当错误。</summary>
    [Fact]
    public void GeminiWithoutTextWrapping_ReportsRequiredObject()
    {
        var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
            Request(), LlmProtocol.Responses, LlmProtocol.Gemini));
        Assert.Equal("tool_result_object_required", Assert.Single(error.Diagnostics).Code);
    }

    /// <summary>末尾文本前有一轮工具调用和原始结果。</summary>
    private static JsonObject Request() => JsonNode.Parse("""
        {"model":"public","input":[
          {"role":"user","content":"Look it up."},
          {"role":"assistant","content":"earlier assistant"},
          {"type":"function_call","call_id":"original_call","name":"lookup","arguments":"{}"},
          {"type":"function_call_output","call_id":"original_call","output":"original tool result"},
          {"role":"assistant","content":[{"type":"output_text","text":"prefill tail"}]}
        ]}
        """)!.AsObject();
}
