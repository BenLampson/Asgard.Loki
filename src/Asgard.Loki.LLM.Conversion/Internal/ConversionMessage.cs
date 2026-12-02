using System.Text.Json.Nodes;

namespace Asgard.Loki.LLM.Conversion.Internal;

/// <summary>仅在可选转换包内存在的有序消息块，不作为原生调用统一模型。</summary>
internal sealed class ConversionMessage(string role)
{
    /// <summary>消息角色。</summary>
    internal string Role { get; } = role;
    /// <summary>保留顺序的文本、图片、函数调用和结果。</summary>
    internal List<JsonObject> Blocks { get; } = [];
    /// <summary>读取 Responses 原生消息内容时产生了损耗，不能再将它视为可省略的纯文本预填。</summary>
    internal bool HasContentLoss { get; set; }
}
