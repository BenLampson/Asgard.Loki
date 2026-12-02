using System.Text.Json;
using Asgard.Loki.Testing;
using Xunit;

namespace Asgard.Loki.Image.OpenAI.Tests;

/// <summary>原生接口在传输前拒绝明确不支持的输出组合，避免可预知的上游错误。</summary>
public sealed class ImageOutputCompatibilityTests
{
    /// <summary>生成流不能请求 SVG/GIF，也不能隐式改成非流式。</summary>
    [Theory]
    [InlineData("svg")]
    [InlineData("gif")]
    public async Task GenerationStream_RejectsNonStreamingFormats(string format)
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var adapter = new OpenAiImageAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        var request = new ImageGenerationRequest { Model = "pictures", Prompt = "native" };
        request.Parameters["output_format"] = JsonSerializer.SerializeToElement(format);
        await Assert.ThrowsAsync<NotSupportedException>(async () =>
        {
            await foreach (var _ in adapter.StreamAsync(request, TestContext.Current.CancellationToken)) { }
        });
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>在发请求前拒绝输出数量、部分图片、压缩或帧设置冲突。</summary>
    [Theory]
    [InlineData("svg", "n", "2")]
    [InlineData("svg", "partial_images", "1")]
    [InlineData("gif", "output_compression", "80")]
    [InlineData("png", "frame_count", "8")]
    [InlineData("jpeg", "background", "\"transparent\"")]
    public async Task Generation_RejectsIncompatibleSettings(string format, string name, string json)
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var adapter = new OpenAiImageAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        var request = new ImageGenerationRequest { Model = "pictures", Prompt = "native" };
        request.Parameters["output_format"] = JsonSerializer.SerializeToElement(format);
        request.Parameters[name] = JsonSerializer.Deserialize<JsonElement>(json);
        await Assert.ThrowsAsync<ArgumentException>(() => adapter.GenerateAsync(request, TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>帧数、帧时长和 SVG 作者设置要求显式且类型正确的输出格式。</summary>
    [Theory]
    [InlineData(null, "frame_count", "8")]
    [InlineData("null", "frame_duration_ms", "200")]
    [InlineData("{}", "svg", """{"model":"svg-author"}""")]
    public async Task FormatSpecificOptions_RequireMatchingFormat(string? formatJson, string name, string value)
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var adapter = new OpenAiImageAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        var request = new ImageGenerationRequest { Model = "pictures", Prompt = "native" };
        if (formatJson is not null) request.Parameters["output_format"] = JsonSerializer.Deserialize<JsonElement>(formatJson);
        request.Parameters[name] = JsonSerializer.Deserialize<JsonElement>(value);
        await Assert.ThrowsAsync<ArgumentException>(() => adapter.GenerateAsync(request, TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>无格式专属配置时，省略与显式空值都保留原始语义。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DefaultFormat_PreservesOmissionOrNull(bool explicitNull)
    {
        using var handler = new StubHttpHandler(async (message, token) =>
        {
            using var doc = JsonDocument.Parse(await message.Content!.ReadAsByteArrayAsync(token));
            Assert.Equal(explicitNull, doc.RootElement.TryGetProperty("output_format", out var format));
            if (explicitNull) Assert.Equal(JsonValueKind.Null, format.ValueKind);
            Assert.Equal(JsonValueKind.Null, doc.RootElement.GetProperty("frame_count").ValueKind);
            return EditFixture.Response();
        });
        var request = new ImageGenerationRequest { Model = "pictures", Prompt = "native" };
        request.Parameters["frame_count"] = JsonSerializer.Deserialize<JsonElement>("null");
        if (explicitNull) request.Parameters["output_format"] = JsonSerializer.Deserialize<JsonElement>("null");
        var adapter = new OpenAiImageAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        await adapter.GenerateAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(1, handler.Calls);
    }

    /// <summary>表单编辑提交专属帧参数时必须提供 GIF 格式，失败发生在读取上传前。</summary>
    [Fact]
    public async Task MultipartEdit_RejectsFrameOptionsWithoutGifBeforeReading()
    {
        using var image = new EditReadStream([1]);
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var adapter = new OpenAiImageEditAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        var form = EditFixture.Multipart(image, Stream.Null, Stream.Null, "minimal") with { Fields = [new("frame_count", "8")] };
        await Assert.ThrowsAsync<ArgumentException>(() => adapter.EditMultipartAsync(form, TestContext.Current.CancellationToken));
        Assert.Equal(0, image.Reads);
        Assert.Equal(0, handler.Calls);
    }

    /// <summary>编辑路径不接受 SVG 或带遮罩的 GIF，且拒绝时不读取任何文件。</summary>
    [Theory]
    [InlineData("svg", false)]
    [InlineData("svg", true)]
    [InlineData("gif", false)]
    [InlineData("gif", true)]
    public async Task Edit_RejectsUnsupportedOutput(string format, bool multipart)
    {
        using var image = new EditReadStream([1]);
        using var mask = new EditReadStream([2]);
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException("不应发送 HTTP。"));
        var adapter = new OpenAiImageEditAdapter(new StubHttpClientFactory(handler), EditFixture.Options);
        var json = EditFixture.Request();
        json.Parameters["output_format"] = JsonSerializer.SerializeToElement(format);
        var form = EditFixture.Multipart(image, Stream.Null, Stream.Null, "minimal") with
        {
            Fields = [new("output_format", format)],
            Mask = new() { Content = mask, FileName = "mask.png" }
        };
        var ct = TestContext.Current.CancellationToken;
        var error = await Record.ExceptionAsync(() => multipart ? adapter.EditMultipartAsync(form, ct) : adapter.EditAsync(json, ct));
        if (format == "svg") Assert.IsType<NotSupportedException>(error);
        else Assert.IsType<ArgumentException>(error);
        Assert.Equal(0, image.Reads);
        Assert.Equal(0, mask.Reads);
        Assert.Equal(0, handler.Calls);
    }
}
