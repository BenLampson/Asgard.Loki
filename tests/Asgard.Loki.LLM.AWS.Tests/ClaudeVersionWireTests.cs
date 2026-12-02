using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;

namespace Asgard.Loki.LLM.AWS.Tests;

/// <summary>验证同一新版 Claude 日期在两种 Bedrock 原生调用中的位置及默认头隔离。</summary>
public sealed class ClaudeVersionWireTests
{
    private const string Version = "2026-10-21";
    private const string RuntimeModel = "global.anthropic.claude-opus-4-7";
    private const string Input = """{"messages":[{"role":"user","content":"Hello"}],"max_tokens":16}""";

    [Fact]
    public async Task RuntimeInvokeModel_SendsDateInBody()
    {
        using var handler = new StubHttpHandler(async (request, token) =>
        {
            Assert.Equal($"/model/{RuntimeModel}/invoke", request.RequestUri!.AbsolutePath);
            Assert.False(request.Headers.Contains("anthropic-version"));
            var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(token))!.AsObject();
            Assert.Equal(Version, body["anthropic_version"]!.GetValue<string>());
            Assert.False(body.ContainsKey("model"));
            return AwsFixture.Reply();
        });
        var provider = new AwsLlmProvider(new AwsHttpFactory(handler), new() { Region = "us-east-1", ClaudeAnthropicVersion = Version });
        var context = ApiKeyFixture.Context(false, AwsFixture.Target() with { UpstreamModel = RuntimeModel, BaseAddress = new("https://runtime.invalid/") });
        await provider.CreateAsync(JsonNode.Parse(Input)!.AsObject(), context, TestContext.Current.CancellationToken);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task MantleMessages_SignsDateInHeader()
    {
        const string model = "anthropic.claude-opus-5-5";
        var clock = new AwsClock();
        using var handler = new StubHttpHandler(async (request, token) =>
        {
            Assert.Equal("/anthropic/v1/messages", request.RequestUri!.AbsolutePath);
            Assert.Equal(Version, Assert.Single(request.Headers.GetValues("anthropic-version")));
            Assert.Contains("anthropic-version", Assert.Single(request.Headers.GetValues("Authorization")));
            var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(token))!.AsObject();
            Assert.Equal(model, body["model"]!.GetValue<string>());
            Assert.False(body.ContainsKey("anthropic_version"));
            return AwsFixture.Reply();
        });
        var provider = new AwsMantleLlmProvider(new AwsHttpFactory(handler), new AwsCredentialSource(clock),
            new() { Region = "us-east-1", AnthropicVersion = Version }, timeProvider: clock);
        await provider.CreateAsync(JsonNode.Parse(Input)!.AsObject(),
            MantleFixture.Context(MantleFixture.Target(model: model)), TestContext.Current.CancellationToken);
        Assert.Equal(1, handler.Calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RuntimeInvokeModel_RejectsInheritedVersionHeaderBeforeSend(bool sigV4)
    {
        var clock = new AwsClock();
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("unexpected request"));
        var factory = new AwsHttpFactory(handler) { DefaultHeader = "anthropic-version" };
        var options = new AwsLlmOptions { Region = "us-east-1", ClaudeAnthropicVersion = Version };
        var provider = sigV4
            ? new AwsLlmProvider(factory, new AwsCredentialSource(clock), options, timeProvider: clock)
            : new AwsLlmProvider(factory, options);
        var context = sigV4 ? AwsFixture.Context() : ApiKeyFixture.Context(false);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            provider.CreateAsync(JsonNode.Parse(Input)!.AsObject(), context, TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }
}
