using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>检查转换后实际的 Gemini 工具轮次以及签名要求的请求边界。</summary>
public sealed class GeminiToolHistoryPolicyTests
{
    /// <summary>两次并行调用与两份结果分别共用模型轮和用户轮，函数身份和先后顺序保持不变。</summary>
    [Fact]
    public void ParallelResponsesItems_StayInOneGeminiTurnPerRole()
    {
        var request = Request();
        var original = request.ToJsonString();
        var converted = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.Responses, LlmProtocol.Gemini);
        var expected = JsonNode.Parse("""
            {"model":"public","contents":[
              {"role":"user","parts":[{"text":"Compare the two places."}]},
              {"role":"model","parts":[{"text":"I will look up both."},
                {"functionCall":{"id":"a","name":"lookup","args":{"city":"Paris"}}},
                {"functionCall":{"id":"b","name":"lookup","args":{"city":"London"}}}]},
              {"role":"user","parts":[
                {"functionResponse":{"id":"a","name":"lookup","response":{"output":15}}},
                {"functionResponse":{"id":"b","name":"lookup","response":{"output":12}}}]}
            ]}
            """);
        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(converted.Data.GetRawText())));
        Assert.Equal(original, request.ToJsonString());
    }

    /// <summary>Chat 的并行结果到达顺序可任意；Gemini 用户轮按原始调用顺序回填同名工具。</summary>
    [Fact]
    public void ParallelChatResults_AreGroupedInCallOrderById()
    {
        var request = JsonNode.Parse("""
            {"model":"public","messages":[
              {"role":"user","content":"Compare."},
              {"role":"assistant","tool_calls":[
                {"type":"function","id":"a","function":{"name":"lookup","arguments":"{}"}},
                {"type":"function","id":"b","function":{"name":"lookup","arguments":"{}"}}]},
              {"role":"tool","tool_call_id":"b","content":"{\"value\":2}"},
              {"role":"tool","tool_call_id":"a","content":"{\"value\":1}"},
              {"role":"user","content":"Continue."}
            ]}
            """)!.AsObject();
        var before = request.ToJsonString();
        var converted = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.ChatCompletions, LlmProtocol.Gemini);
        var turns = converted.Data.GetProperty("contents");
        Assert.Equal(4, turns.GetArrayLength());
        var results = turns[2].GetProperty("parts");
        Assert.Equal(2, results.GetArrayLength());
        for (var index = 0; index < 2; index++)
        {
            var result = results[index].GetProperty("functionResponse");
            Assert.Equal(index == 0 ? "a" : "b", result.GetProperty("id").GetString());
            Assert.Equal(index + 1, result.GetProperty("response").GetProperty("value").GetInt32());
        }
        Assert.Equal(before, request.ToJsonString());
    }

    /// <summary>跨过普通消息、另一次工具调用或漏掉并行结果均不可构造完整的 Gemini 用户轮。</summary>
    [Theory]
    [InlineData("user")]
    [InlineData("model")]
    [InlineData("missing")]
    [InlineData("no-results")]
    public void IncompleteResultTurn_FailsUnderLossConsent(string kind)
    {
        var request = Request();
        var input = request["input"]!.AsArray();
        if (kind == "no-results")
        {
            input.RemoveAt(input.Count - 1);
            input.RemoveAt(input.Count - 1);
        }
        else if (kind == "missing") input.RemoveAt(input.Count - 1);
        else input.Insert(5, JsonNode.Parse(kind == "user" ? """{"role":"user","content":"New turn."}"""
            : """{"type":"function_call","call_id":"c","name":"lookup","arguments":"{}"}"""));
        var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
            request, LlmProtocol.Responses, LlmProtocol.Gemini, new() { AllowLoss = true }));
        Assert.Equal("tool_turn_order_not_representable", Assert.Single(error.Diagnostics).Code);
    }

    /// <summary>签名只要求最近的普通用户输入后的工具轮，历史与 Gemini 原生请求不受影响。</summary>
    [Fact]
    public async Task SignedTarget_RejectsCurrentUnsignedToolTurnBeforeHttp()
    {
        var options = new LlmConversionOptions
        {
            AllowLoss = true, TargetSettings = new() { RequiresGeminiToolThoughtSignatures = true }
        };
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        await using var client = ConvertingProviderTests.Build(handler, LlmProtocol.Responses, LlmProtocol.Gemini, options: options);
        var request = Request();
        var error = await Assert.ThrowsAsync<LlmConversionException>(() => ConvertingProviderTests.CompleteAsync(client, LlmProtocol.Responses, request));
        Assert.Equal("gemini_tool_thought_signature_required", Assert.Single(error.Diagnostics).Code);
        Assert.Equal(0, handler.Calls);

        request["input"]!.AsArray().Add(JsonNode.Parse("""{"role":"user","content":"New question."}"""));
        var converted = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.Responses, LlmProtocol.Gemini, options);
        Assert.Empty(converted.Diagnostics);
        var native = JsonNode.Parse(converted.Data.GetRawText())!.AsObject();
        native["contents"]![1]!["parts"]![1]!["thoughtSignature"] = "opaque-signature";
        var roundTrip = LlmProtocolConverter.ConvertRequest(native, LlmProtocol.Gemini, LlmProtocol.Gemini, options);
        Assert.True(JsonNode.DeepEquals(native, JsonNode.Parse(roundTrip.Data.GetRawText())));
    }

    /// <summary>Responses 的并行调用和结果各自是独立输入项。</summary>
    private static JsonObject Request() => JsonNode.Parse("""
        {"model":"public","input":[
          {"role":"user","content":"Compare the two places."},
          {"role":"assistant","content":"I will look up both."},
          {"type":"function_call","call_id":"a","name":"lookup","arguments":"{\"city\":\"Paris\"}"},
          {"type":"function_call","call_id":"b","name":"lookup","arguments":"{\"city\":\"London\"}"},
          {"type":"function_call_output","call_id":"a","output":"{\"output\":15}"},
          {"type":"function_call_output","call_id":"b","output":"{\"output\":12}"}
        ]}
        """)!.AsObject();
}
