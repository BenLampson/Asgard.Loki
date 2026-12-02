using System.Text.Json.Nodes;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>核对 Claude 原生推理明细、包含推理的输出总量和流式使用时机。</summary>
public sealed class ClaudeThinkingUsageTests
{
    /// <summary>Claude 和 OpenAI 的输出总量都已包含推理，显式零和非零明细都能往返。</summary>
    [Theory]
    [InlineData(LlmProtocol.ChatCompletions, "completion_tokens", "completion_tokens_details", 0)]
    [InlineData(LlmProtocol.Responses, "output_tokens", "output_tokens_details", 4)]
    public void Complete_RoundTripsInclusiveOutput(LlmProtocol protocol, string output, string details, int thinking)
    {
        var source = ConversionFixtures.Response(LlmProtocol.ClaudeMessages);
        source["usage"] = new JsonObject
        {
            ["input_tokens"] = 3, ["output_tokens"] = 6,
            ["output_tokens_details"] = new JsonObject { ["thinking_tokens"] = thinking }
        };
        var result = LlmProtocolConverter.ConvertResponse(source, LlmProtocol.ClaudeMessages, protocol);
        var usage = result.Data.GetProperty("usage");
        Assert.Empty(result.Diagnostics);
        Assert.Equal(6, usage.GetProperty(output).GetInt32());
        Assert.Equal(9, usage.GetProperty("total_tokens").GetInt32());
        Assert.Equal(thinking, usage.GetProperty(details).GetProperty("reasoning_tokens").GetInt32());

        var reverse = LlmProtocolConverter.ConvertResponse(JsonNode.Parse(result.Data.GetRawText())!.AsObject(),
            protocol, LlmProtocol.ClaudeMessages);
        Assert.True(JsonNode.DeepEquals(source["usage"], JsonNode.Parse(reverse.Data.GetProperty("usage").GetRawText())));
    }

    /// <summary>Gemini 的累计推理明细只应出现在 Claude 最后的 message_delta。</summary>
    [Fact]
    public void GeminiStream_OnlyEmitsThinkingBreakdownOnFinalDelta()
    {
        var frames = ConversionFixtures.Stream(LlmProtocol.Gemini).ToArray();
        var usage = JsonNode.Parse("""{"promptTokenCount":3,"candidatesTokenCount":2,"thoughtsTokenCount":4,"totalTokenCount":9}""");
        frames[0]["usageMetadata"] = usage!.DeepClone();
        frames[^1]["usageMetadata"] = usage;
        var stream = new LlmProtocolStreamConverter(LlmProtocol.Gemini, LlmProtocol.ClaudeMessages);
        var emitted = frames.SelectMany(frame => stream.Push(frame)).ToList();
        var start = emitted[0].Data.GetProperty("message").GetProperty("usage");
        Assert.False(start.TryGetProperty("output_tokens_details", out _));
        var delta = Assert.Single(stream.Complete(), f => f.Data.GetProperty("type").GetString() == "message_delta");
        Assert.Equal(6, delta.Data.GetProperty("usage").GetProperty("output_tokens").GetInt32());
        Assert.Equal(4, delta.Data.GetProperty("usage").GetProperty("output_tokens_details").GetProperty("thinking_tokens").GetInt32());
    }

    /// <summary>Claude 尾事件里的累计推理明细随最终 Responses 快照输出。</summary>
    [Fact]
    public void ClaudeStream_ReadsFinalThinkingBreakdown()
    {
        var stream = new LlmProtocolStreamConverter(LlmProtocol.ClaudeMessages, LlmProtocol.Responses);
        foreach (var frame in ConversionFixtures.Stream(LlmProtocol.ClaudeMessages))
        {
            if (frame["type"]!.GetValue<string>() == "message_delta")
                frame["usage"]!["output_tokens_details"] = new JsonObject { ["thinking_tokens"] = 1 };
            stream.Push(frame);
        }
        var usage = stream.Complete()[^1].Data.GetProperty("response").GetProperty("usage");
        Assert.Equal(2, usage.GetProperty("output_tokens").GetInt32());
        Assert.Equal(1, usage.GetProperty("output_tokens_details").GetProperty("reasoning_tokens").GetInt32());
    }

    /// <summary>非法推理计数无法产生合法目标用量，即使调用者允许有损转换。</summary>
    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void InvalidThinkingCount_FailsConversion(int thinking)
    {
        var response = ConversionFixtures.Response(LlmProtocol.ClaudeMessages);
        response["usage"]!["output_tokens_details"] = new JsonObject { ["thinking_tokens"] = thinking };
        Assert.Throws<InvalidDataException>(() => LlmProtocolConverter.ConvertResponse(response,
            LlmProtocol.ClaudeMessages, LlmProtocol.ChatCompletions, new() { AllowLoss = true }));
    }
}
