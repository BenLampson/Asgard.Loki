using System.Text.Json;

namespace Asgard.Loki.Video.Kling.Internal;

/// <summary>按所选原生契约解析创建确认和单任务查询，保留完整原始信封。</summary>
internal static class KlingTaskResult
{
    internal static VideoTaskSnapshot Read(JsonElement envelope, string? expectedId, bool modelInPath)
    {
        if (!envelope.TryGetProperty("data", out var task))
            throw new InvalidDataException("可灵成功信封缺少 data。");
        if (modelInPath && expectedId is not null)
        {
            if (task.ValueKind != JsonValueKind.Array || task.GetArrayLength() != 1)
                throw new InvalidDataException("可灵单任务查询必须返回一个匹配的任务。");
            task = task[0];
        }
        if (task.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("可灵任务结果必须是原生对象。");

        var id = KlingVideoJson.RequiredText(task, modelInPath ? "id" : "task_id");
        try { KlingVideoJson.TaskId(id, modelInPath); }
        catch (ArgumentException error) { throw new InvalidDataException("可灵返回无效任务标识。", error); }
        if (expectedId is not null && id != expectedId)
            throw new InvalidDataException("可灵查询返回了其他任务的结果。");

        var statusField = modelInPath ? "status" : "task_status";
        var status = expectedId is not null || task.TryGetProperty(statusField, out _)
            ? KlingVideoJson.RequiredText(task, statusField) : null;
        var state = status switch
        {
            null or "submitted" => VideoTaskState.Submitted,
            "processing" => VideoTaskState.Running,
            "succeeded" when modelInPath => VideoTaskState.Succeeded,
            "succeed" when !modelInPath => VideoTaskState.Succeeded,
            "failed" => VideoTaskState.Failed,
            _ => VideoTaskState.Unknown
        };
        if (state == VideoTaskState.Succeeded)
        {
            if (!modelInPath) ValidateLegacyVideos(task);
            // 按模型路径的创建确认只携带身份和状态，查询才包含输出。
            else if (expectedId is not null) ValidateOutputs(task);
        }
        return new(id, status, state, envelope);
    }

    private static void ValidateLegacyVideos(JsonElement task)
    {
        if (!task.TryGetProperty("task_result", out var result) || result.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("videos", out var videos) || videos.ValueKind != JsonValueKind.Array || videos.GetArrayLength() == 0)
            throw new InvalidDataException("可灵成功任务缺少原生视频列表。");
        foreach (var video in videos.EnumerateArray())
        {
            if (video.ValueKind != JsonValueKind.Object) throw new InvalidDataException("可灵视频结果必须是原生对象。");
            _ = KlingVideoJson.RequiredText(video, "url");
        }
    }

    private static void ValidateOutputs(JsonElement task)
    {
        if (!task.TryGetProperty("outputs", out var outputs) || outputs.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("可灵成功任务缺少原生输出列表。");
        var hasVideo = false;
        foreach (var output in outputs.EnumerateArray())
        {
            if (output.ValueKind != JsonValueKind.Object) throw new InvalidDataException("可灵输出必须是原生对象。");
            if (KlingVideoJson.RequiredText(output, "type") != "video") continue;
            _ = KlingVideoJson.RequiredText(output, "url");
            hasVideo = true;
        }
        if (!hasVideo) throw new InvalidDataException("可灵成功视频任务缺少视频输出。");
    }
}
