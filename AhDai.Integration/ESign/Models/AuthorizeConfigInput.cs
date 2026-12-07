using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 授权配置项
/// </summary>
public class AuthorizeConfigInput
{
    /// <summary>
    /// 设置页面中权限范围，参数值如下：
    /// </summary>
    [JsonPropertyName("authorizedScopes")]
    public string[] AuthorizedScopes { get; set; } = default!;
}
