using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>覆盖 Messages 的可空响应字段、描述性用量和不能丢失的上游原文。</summary>
public sealed class ClaudeResponseEnvelopeTests
{
    private const LlmProtocol Claude = LlmProtocol.ClaudeMessages;

    private static JsonObject Message() => JsonNode.Parse("""
        {
          "id":"msg_1","type":"message","role":"assistant","model":"claude-opus-5-5",
          "content":[{"type":"text","text":"Hello","citations":null}],
          "container":null,"diagnostics":null,"stop_details":null,"stop_reason":"end_turn","stop_sequence":null,
          "usage":{"input_tokens":12,"output_tokens":9,"cache_read_input_tokens":0,"cache_creation_input_tokens":0,
            "cache_creation":{"ephemeral_1h_input_tokens":0,"ephemeral_5m_input_tokens":0},
            "output_tokens_details":{"thinking_tokens":2},"service_tier":"standard","speed":"standard",
            "inference_geo":"global","server_tool_use":{"web_search_requests":0,"web_fetch_requests":0}}
        }
        """)!.AsObject();

    [Theory]
    [InlineData(LlmProtocol.ChatCompletions)]
    [InlineData(LlmProtocol.Responses)]
    public void Complete_PreservesSourceAndMapsTextAndUsage(LlmProtocol target)
    {
        var source = Message();
        var original = JsonSerializer.SerializeToElement(source);
        var result = LlmProtocolConverter.ConvertResponse(source, Claude, target);
        Assert.Empty(result.Diagnostics);
        Assert.True(JsonElement.DeepEquals(original, result.OriginalData));
        var output = result.Data;
        var chat = target == LlmProtocol.ChatCompletions;
        var text = chat ? output.GetProperty("choices")[0].GetProperty("message").GetProperty("content") :
            output.GetProperty("output")[0].GetProperty("content")[0].GetProperty("text");
        Assert.Equal("Hello", text.GetString());
        var usage = output.GetProperty("usage");
        Assert.Equal(21, usage.GetProperty("total_tokens").GetInt32());
        Assert.Equal(2, usage.GetProperty(chat ? "completion_tokens_details" : "output_tokens_details").GetProperty("reasoning_tokens").GetInt32());
        Assert.False(usage.TryGetProperty("service_tier", out _));
    }

    [Theory]
    [InlineData("diagnostics", """{"cache_miss_reason":null}""")]
    [InlineData("container", """{"id":"container_1"}""")]
    [InlineData("stop_details", """{"type":"refusal"}""")]
    [InlineData("unknown_field", "null")]
    [InlineData("usage.server_tool_use", """{"web_search_requests":1}""")]
    [InlineData("usage.server_tool_use", """{"unrecognized_counter":0}""")]
    [InlineData("usage.speed", """ "future-speed" """)]
    [InlineData("citations", """[{"type":"web_search_result_location"}]""")]
    public void Complete_RejectsUnrepresentedSourceInformation(string path, string json)
    {
        var source = Message();
        var node = path.StartsWith("usage.", StringComparison.Ordinal) ? source["usage"]!.AsObject() :
            path == "citations" ? source["content"]![0]!.AsObject() : source;
        node[path.Split('.')[^1]] = JsonNode.Parse(json);
        Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertResponse(source, Claude, LlmProtocol.ChatCompletions));
    }

    [Theory]
    [InlineData(LlmProtocol.ChatCompletions)]
    [InlineData(LlmProtocol.Responses)]
    public void Stream_HandlesNullableMessageAndDeltaFields(LlmProtocol target)
    {
        var converter = new LlmProtocolStreamConverter(Claude, target);
        var start = Message();
        start["content"] = new JsonArray();
        start["stop_reason"] = null;
        converter.Push(new() { ["type"] = "message_start", ["message"] = start });
        var block = JsonNode.Parse("""{"type":"content_block_start","index":0,"content_block":{"type":"text","text":"Hello","citations":[]}}""")!.AsObject();
        var results = converter.Push(block);
        Assert.Contains(results, result => JsonElement.DeepEquals(JsonSerializer.SerializeToElement(block), result.OriginalData));
        converter.Push(new() { ["type"] = "content_block_stop", ["index"] = 0 });
        var delta = JsonNode.Parse("""
            {"type":"message_delta","delta":{"stop_reason":"end_turn","stop_sequence":null,"stop_details":null,"container":null},
            "usage":{"output_tokens":10,"output_tokens_details":{"thinking_tokens":3},"server_tool_use":null}}
            """)!.AsObject();
        converter.Push(delta);
        converter.Push(new() { ["type"] = "message_stop" });
        Assert.NotEmpty(converter.Complete());
        Assert.Empty(converter.Diagnostics);
    }

    [Theory]
    [InlineData("stop_details", """{"type":"refusal"}""")]
    [InlineData("container", """{"id":"container_1"}""")]
    [InlineData("future", "null")]
    public void Stream_RejectsUnrepresentedTerminalFields(string field, string json)
    {
        var converter = new LlmProtocolStreamConverter(Claude, LlmProtocol.Responses);
        converter.Push(ConversionFixtures.Stream(Claude).First());
        var delta = new JsonObject { ["stop_reason"] = "end_turn", [field] = JsonNode.Parse(json) };
        Assert.Throws<LlmConversionException>(() => converter.Push(new() { ["type"] = "message_delta", ["delta"] = delta }));
    }
}
