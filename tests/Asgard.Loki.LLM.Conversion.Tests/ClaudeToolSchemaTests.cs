using System.Text.Json.Nodes;
using Xunit;

namespace Asgard.Loki.LLM.Conversion.Tests;

/// <summary>Claude 工具输入的顶层组合约束无法通过合并属性等价表达。</summary>
public sealed class ClaudeToolSchemaTests
{
    /// <summary>即使允许有损转换也不能扩大工具接收的参数范围。</summary>
    [Theory]
    [InlineData("oneOf")]
    [InlineData("anyOf")]
    [InlineData("allOf")]
    public void RootComposition_ReportsToolAndKeyword(string keyword)
    {
        var request = ConversionFixtures.Request(LlmProtocol.Responses);
        request["tools"]![0]!["parameters"]![keyword] = JsonNode.Parse("""[{"required":["a"]},{"required":["b"]}]""");
        var error = Assert.Throws<LlmConversionException>(() => LlmProtocolConverter.ConvertRequest(
            request, LlmProtocol.Responses, LlmProtocol.ClaudeMessages, new() { AllowLoss = true }));
        Assert.Contains(error.Diagnostics, d => d.Code == "unsupported_tool_schema" && d.Path == "$.tools[0].input_schema." + keyword);
    }

    /// <summary>对象内部的组合表达式保留原样。</summary>
    [Fact]
    public void NestedComposition_PreservesSchema()
    {
        var request = ConversionFixtures.Request(LlmProtocol.Responses);
        var schema = request["tools"]![0]!["parameters"]!;
        schema["properties"]!["x"] = JsonNode.Parse("""{"anyOf":[{"type":"integer"},{"type":"null"}]}""");
        var result = LlmProtocolConverter.ConvertRequest(request, LlmProtocol.Responses, LlmProtocol.ClaudeMessages);
        var actual = result.Data.GetProperty("tools")[0].GetProperty("input_schema");
        Assert.True(JsonNode.DeepEquals(schema, JsonNode.Parse(actual.GetRawText())));
    }
}
