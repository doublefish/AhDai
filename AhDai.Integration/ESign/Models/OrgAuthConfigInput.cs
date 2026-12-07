using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 组织机构认证配置项
/// </summary>
public class OrgAuthConfigInput
{
    /// <summary>
    /// 机构账号ID
    /// </summary>
    [JsonPropertyName("orgId")]
    public string OrgId { get; set; } = default!;
    /// <summary>
    /// 组织机构名称
    /// </summary>
    [JsonPropertyName("orgName")]
    public string OrgName { get; set; } = default!;
    /// <summary>
    /// 组织机构身份附加信息
    /// </summary>
    [JsonPropertyName("orgInfo")]
    public OrgAuthInput OrgInfo { get; set; } = default!;
    /// <summary>
    /// 机构实名认证页面配置项
    /// </summary>
    [JsonPropertyName("orgAuthPageConfig")]
    public OrgAuthPageConfigInput? OrgAuthPageConfig { get; set; }
    /// <summary>
    /// 经办人身份信息
    /// （如果不传经办人个人的账号信息，则需要经办人自主在页面填写手机号/邮箱进行验证码回填注册）
    /// </summary>
    [JsonPropertyName("transactorInfo")]
    public TransactorInfoInput? TransactorInfo { get; set; }
    /// <summary>
    /// 经办人认证页面设置
    /// </summary>
    [JsonPropertyName("transactorAuthPageConfig")]
    public TransactorAuthPageConfigInput? TransactorAuthPageConfig { get; set; }
}
