using System.Text.Json;
using System.Text.Json.Nodes;
using Asgard.Loki.Testing;
using Xunit;
using static Asgard.Loki.Video.Kling.Tests.KlingFixture;

namespace Asgard.Loki.Video.Kling.Tests;

/// <summary>经由公开入口验证按模型路径提交、独立查询、结果关联和原生多模态参数。</summary>
public sealed class KlingModelPathTests
{
    [Theory]
    [InlineData(KlingVideoOperation.TextToVideoByModel, "text-to-video",
        """{"prompt":"A sailboat turning","settings":{"aspect_ratio":"4:3","duration":5}}""")]
    [InlineData(KlingVideoOperation.ImageToVideoByModel, "image-to-video",
        """{"contents":[{"type":"first_frame","id":"boat","url":"https://media.invalid/boat"},{"type":"prompt","text":"Animate @boat"}],"settings":{"dynamic_range":"hdr","resolution":"4k"}}""")]
    [InlineData(KlingVideoOperation.OmniVideoByModel, "omni-video",
        """{"contents":[{"type":"base_video","id":"clip","url":"https://media.invalid/clip"},{"type":"prompt","text":"Edit @clip"}],"settings":{"aspect_ratio":"3:4"},"future":[null,false,9007199254740993]}""")]
    public async Task SubmitAndGet_SendNativeWireAndPreserveEnvelope(KlingVideoOperation operation, string route, string body)
    {
        const string createResponse = """{"code":0,"request_id":"req-1","data":{"id":"task/a?b","status":"submitted"}}""";
        const string queryResponse = """
            {"code":0,"data":[{"id":"task/a?b","status":"succeeded","outputs":[
                {"type":"image","url":"https://media.invalid/preview"},
                {"type":"video","url":"https://media.invalid/clip","duration":"5.04","watermark_url":"https://media.invalid/wm"}
            ],"usage":{"output_duration":5},"future":9007199254740993}]}
            """;
        using var handler = new StubHttpHandler(async (message, ct) =>
        {
            Assert.Equal("Bearer fixture-api-key", message.Headers.Authorization!.ToString());
            if (message.Method == HttpMethod.Post)
            {
                Assert.Equal($"https://kling.invalid/prefix/{route}/kling-4.0", message.RequestUri!.AbsoluteUri);
                using var expected = JsonDocument.Parse(body);
                using var actual = JsonDocument.Parse(await message.Content!.ReadAsByteArrayAsync(ct));
                Assert.True(JsonElement.DeepEquals(expected.RootElement, actual.RootElement));
                return Json(createResponse);
            }
            Assert.Equal(HttpMethod.Get, message.Method);
            Assert.Equal("https://kling.invalid/prefix/tasks?task_ids=task%2Fa%3Fb", message.RequestUri!.AbsoluteUri);
            return Json(queryResponse);
        });
        var options = Options(operation, KlingVideoAuthentication.ApiKey, "kling-4.0", "https://kling.invalid/prefix/");
        var factory = new StubHttpClientFactory(handler);
        await using var original = Build(factory, options);
        var request = new VideoTaskRequest { Model = "video", Parameters = JsonNode.Parse(body)!.AsObject() };
        var task = await original.Video.SubmitAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(VideoTaskState.Submitted, task.Snapshot.State);
        var reference = JsonSerializer.Deserialize<VideoTaskReference>(JsonSerializer.Serialize(task.Reference))!;

        await using var rebuilt = Build(factory, options);
        var result = await rebuilt.Video.GetAsync(reference, TestContext.Current.CancellationToken);
        Assert.Equal(VideoTaskState.Succeeded, result.Snapshot.State);
        using var expectedEnvelope = JsonDocument.Parse(queryResponse);
        Assert.True(JsonElement.DeepEquals(expectedEnvelope.RootElement, result.Snapshot.Data));
        Assert.Equal(2, handler.Calls);
    }

    [Theory]
    [InlineData("""[]""")]
    [InlineData("""{"id":"one","status":"processing"}""")]
    [InlineData("""[{"id":"other","status":"processing"}]""")]
    [InlineData("""[{"id":"one","status":"processing"},{"id":"one","status":"processing"}]""")]
    [InlineData("""[{"id":"one"}]""")]
    [InlineData("""[{"id":"one","status":"succeeded","outputs":[{"type":"image","url":"preview"}]}]""")]
    [InlineData("""[{"id":"one","status":"succeeded","outputs":[{"type":"video","url":"first"},{"type":"video"}]}]""")]
    public async Task Query_RejectsMissingForeignAmbiguousOrIncompleteTask(string data)
    {
        using var handler = new StubHttpHandler((_, _) => Task.FromResult(Json("""{"code":0,"data":""" + data + "}")));
        var options = Options(KlingVideoOperation.OmniVideoByModel, KlingVideoAuthentication.ApiKey, "kling-4.0");
        var adapter = new KlingVideoAdapter(new StubHttpClientFactory(handler), options);
        await Assert.ThrowsAsync<InvalidDataException>(() => adapter.GetAsync("one", TestContext.Current.CancellationToken));
        Assert.Equal(1, handler.Calls);
    }

    [Theory]
    [InlineData("processing", VideoTaskState.Running)]
    [InlineData("failed", VideoTaskState.Failed)]
    [InlineData("succeed", VideoTaskState.Unknown)]
    [InlineData("future", VideoTaskState.Unknown)]
    public async Task Query_PreservesNativeStatusAndMessage(string status, VideoTaskState state)
    {
        var response = JsonSerializer.Serialize(new { code = 0, data = new[] { new { id = "one", status, message = "detail" } } });
        using var handler = new StubHttpHandler((_, _) => Task.FromResult(Json(response)));
        var options = Options(KlingVideoOperation.TextToVideoByModel, KlingVideoAuthentication.ApiKey, "kling-4.0");
        var adapter = new KlingVideoAdapter(new StubHttpClientFactory(handler), options);
        var result = await adapter.GetAsync("one", TestContext.Current.CancellationToken);
        Assert.Equal(state, result.State);
        Assert.Equal(status, result.NativeStatus);
        Assert.Equal("detail", result.Data.GetProperty("data")[0].GetProperty("message").GetString());
    }

    [Fact]
    public async Task RejectsLegacyAuthUnsafePathAndBatchIdsBeforeIo()
    {
        using var handler = new StubHttpHandler((_, _) => throw new InvalidOperationException());
        var factory = new StubHttpClientFactory(handler);
        const KlingVideoOperation operation = KlingVideoOperation.TextToVideoByModel;
        Assert.Throws<ArgumentException>(() => new KlingVideoAdapter(factory, Options(operation, KlingVideoAuthentication.AccessKeyJwt)));
        foreach (var model in new[] { "..", "part/other", "model?x", "model%2fy" })
            Assert.Throws<ArgumentException>(() => new KlingVideoAdapter(factory, Options(operation, KlingVideoAuthentication.ApiKey, model)));

        var adapter = new KlingVideoAdapter(factory, Options(operation, KlingVideoAuthentication.ApiKey, "kling-4.0"));
        await Assert.ThrowsAsync<ArgumentException>(() => adapter.GetAsync("one,two", TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }
}
