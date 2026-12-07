using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 经办人身份信息
/// </summary>
public class TransactorInfoInput
{
    /// <summary>
    /// 账号ID
    /// </summary>
    [JsonPropertyName("psnId")]
    public string PsnId { get; set; } = default!;
    /// <summary>
    /// 账号标识（手机号/邮箱）
    /// </summary>
    [JsonPropertyName("psnAccount")]
    public string PsnAccount { get; set; } = default!;
    /// <summary>
    /// 身份信息
    /// </summary>
    [JsonPropertyName("psnInfo")]
    public PersonAuthInput PsnInfo { get; set; } = default!;
}
