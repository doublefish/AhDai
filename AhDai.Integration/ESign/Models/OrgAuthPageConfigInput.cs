using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 机构实名认证页面配置项
/// </summary>
public class OrgAuthPageConfigInput
{
    /// <summary>
    /// 指定页面中默认选择的机构认证方式：
    /// ORG_BANK_TRANSFER - 对公账户打款认证
    /// ORG_ALIPAY_CREDIT - 法人快捷认证（必须操作人为法定代表人本人场景才会显示，需要法人支付宝刷脸授权完成认证）
    /// ORG_LEGALREP_INVOLVED - 法定代表人认证/法人授权认证（如操作人为法定代表人本人操作则为法定代表人认证，如非法定代表人本人则为法人授权认证）
    /// </summary>
    [JsonPropertyName("orgDefaultAuthMode")]
    public string OrgDefaultAuthMode { get; set; } = default!;
    /// <summary>
    /// 设置页面中可选择的机构认证方式，若不传此参数，则可选择全部认证方式
    /// ORG_BANK_TRANSFER - 对公账户打款认证
    /// ORG_ALIPAY_CREDIT - 法人快捷认证（必须操作人为法定代表人本人场景才会显示，需要法人支付宝刷脸授权完成认证）
    /// ORG_LEGALREP_INVOLVED - 法定代表人认证/法人授权认证（如操作人为法定代表人本人操作则为法定代表人认证，如非法定代表人本人则为法人授权认证）
    /// </summary>
    [JsonPropertyName("orgAvailableAuthModes")]
    public string[]? OrgAvailableAuthModes { get; set; }
    /// <summary>
    /// 设置页面中可编辑的信息，不传此参数，页面默认不允许编辑机构信息。
    /// orgNum - 机构证件号（如果账号已实名，传了该字段，页面也是不可编辑更改的，因为证件号是唯一标识）
    /// legalRepName - 法定代表人姓名
    /// orgBankAccountNum - 企业对公打款银行账户
    /// </summary>
    [JsonPropertyName("orgEditableFields")]
    public string[]? OrgEditableFields { get; set; }
}
