using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 重定向配置项
/// </summary>
public class RedirectConfigInput
{
    /// <summary>
    /// 跳转页面（除app和小程序端集成外，地址需符合 https /http 协议地址）
    /// </summary>
    [JsonPropertyName("redirectUrl")]
    public string? RedirectUrl { get; set; }
    /// <summary>
    /// 操作完成重定向跳转延迟时间，单位秒（可选值0、3，默认值为 3）
    /// 传0时，签署完成直接跳转重定向地址；
    /// 传3时，展示签署完成结果页，倒计时3秒后，自动跳转重定向地址。
    /// 当redirectUrl不传的情况下，该字段无需传入，认证完成结果页不跳转。
    /// </summary>
    [JsonPropertyName("redirectDelayTime")]
    public int? RedirectDelayTime { get; set; }
}
