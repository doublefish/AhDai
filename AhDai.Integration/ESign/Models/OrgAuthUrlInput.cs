using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 获取机构认证授权页面链接
/// <see href="https://open.esign.cn/doc/opendoc/auth3/kcbdu7">接口文档</see>
/// </summary>
public class OrgAuthUrlInput
{
    /// <summary>
    /// 组织机构认证配置项
    /// </summary>
    [JsonPropertyName("orgAuthConfig")]
    public OrgAuthConfigInput OrgAuthConfig { get; set; } = default!;
    /// <summary>
    /// 机构授权配置项
    /// </summary>
    [JsonPropertyName("authorizeConfig")]
    public AuthorizeConfigInput AuthorizeConfig { get; set; } = default!;
    /// <summary>
    /// 认证完成重定向配置项
    /// </summary>
    [JsonPropertyName("redirectConfig")]
    public RedirectConfigInput RedirectConfig { get; set; } = default!;
    /// <summary>
    /// 当前经办人非企业管理员的情况下，是否需要为其获取企业全部印章的用印权限，默认false
    /// </summary>
    [JsonPropertyName("transactorUseSeal")]
    public bool? TransactorUseSeal { get; set; }
    /// <summary>
    /// 指定客户端类型，默认值 ALL（注意参数值全部为英文大写）
    /// ALL - 自动适配移动端或PC端
    /// H5 - 移动端适配
    /// PC - PC端适配
    /// </summary>
    [JsonPropertyName("clientType")]
    public string? ClientType { get; set; }
    /// <summary>
    /// 接收回调通知的Web地址（需符合 https /http 协议），通知开发者用户认证和授权的完成情况。
    /// </summary>
    [JsonPropertyName("notifyUrl")]
    public string? NotifyUrl { get; set; }
    /// <summary>
    /// AppScheme，用于支付宝人脸认证重定向时唤起指定App。
    /// 示例值：esign://demo/realBack
    /// </summary>
    [JsonPropertyName("appScheme")]
    public string? AppScheme { get; set; }
    /// <summary>
    /// 企业身份信息校验配置项（以开发者当前传入的企业证件号为唯一标识去校验当前企业名称与在e签宝已有的企业名称不一致时，该如何处理），默认：false
    /// true - 接口报错，不能发起（提示：传入的企业信息与e签宝已有信息不一致）
    /// false - 不报错，正常发起（用户登录进入页面后需按照当前传入信息重新企业实名认证，适用于企业更名场景）
    /// </summary>
    [JsonPropertyName("orgIdentityVerify")]
    public bool? OrgIdentityVerify { get; set; }
    /// <summary>
    /// 通知类型，允许多种通知方式，请使用英文逗号分隔
    /// "" - 不通知（默认值）
    /// 1 - 短信通知（请确认开通【身份核验服务】或【电子签名流量费（分项）认证】中的子项：【短信服务】，否则短信通知收不到）
    /// 2 - 邮件通知
    /// </summary>
    [JsonPropertyName("noticeTypes")]
    public string? NoticeTypes { get; set; }
    /// <summary>
    /// 数字证书类型，默认：0
    /// 0 - 读取当前开发者appId证书申领配置项配置（默认基础级证书）
    /// 1 - 高等级证书
    /// </summary>
    [JsonPropertyName("applyCertType")]
    public int? ApplyCertType { get; set; }
}
