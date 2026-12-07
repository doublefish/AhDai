using System.Text.Json.Serialization;

namespace AhDai.Integration.ESign.Models;

/// <summary>
/// 经办人认证页面设置
/// </summary>
public class TransactorAuthPageConfigInput
{
    /// <summary>
    /// 设置页面中默认选择的实名认证方式，可选值如下：
    /// PSN_FACE - 人脸识别认证（默认值）
    /// PSN_MOBILE3 - 手机运营商三要素认证
    /// PSN_BANKCARD4 - 银行卡四要素认证
    /// 以下方式如需使用，请联系交付顾问开通：
    /// PSN_AUDIO_VIDEO_ESIGN - H5智能视频认证
    /// 【注】使用iframe内嵌集成不支持对接刷脸方式
    /// </summary>
    [JsonPropertyName("psnDefaultAuthMode")]
    public string PsnDefaultAuthMode { get; set; } = default!;
    /// <summary>
    /// 设置页面中可选择的个人认证方式范围，若不传此参数，则可选择全部认证方式。
    /// PSN_FACE - 人脸识别认证
    /// PSN_MOBILE3 - 手机运营商三要素认证
    /// PSN_BANKCARD4 - 银行卡四要素认证
    /// 以下方式如需使用，请联系交付顾问开通：
    /// PSN_AUDIO_VIDEO_ESIGN - H5智能视频认证
    /// 【注】使用iframe内嵌集成不支持对接刷脸方式
    /// </summary>
    [JsonPropertyName("psnAvailableAuthModes")]
    public string[]? PsnAvailableAuthModes { get; set; }
    /// <summary>
    /// H5智能视频认证模板ID，请联系e签宝交付顾问提供
    /// 【注】同级psnAvailableAuthModes（个人实名认证方式）包含智能视频认证时可用
    /// </summary>
    [JsonPropertyName("audioVideoTemplateId")]
    public string? AudioVideoTemplateId { get; set; }
    /// <summary>
    /// H5智能视频认证文案中的动态朗读内容，动态内容 Key和Value值（支持自定义key和Value），格式如下：
    /// "audioVideoActiveField":[{"key":"name","value":"张三"},{"key":"idno","value":"12345678"}]
    /// 【注】：与 audioVideoTemplateId（智能视频认证模板ID）配套使用，请联系e签宝交付顾问进行配置
    /// </summary>
    [JsonPropertyName("audioVideoActiveField")]
    public string? AudioVideoActiveField { get; set; }
    /// <summary>
    /// 通过银行卡认证或运营商认证方式时，是否使用详情版（如指定则核验失败可返回具体不匹配信息），传空默认为普通版。
    /// PSN_MOBILE3 - 手机运营商三要素认证
    /// PSN_BANKCARD4 - 银行卡四要素认证
    /// 【注】详情版：针对个人认证失败可以返回具体的不匹配信息，需要单独购买，具体购买方式请咨询e签宝商务人员；普通版：只返回信息比对核验失败，不会返回具体的不匹配信息。
    /// </summary>
    [JsonPropertyName("advancedVersion")]
    public string? AdvancedVersion { get; set; }
    /// <summary>
    /// 设置页面中可编辑的个人信息字段，不传此参数，页面默认不允许编辑个人信息。
    /// name - 个人姓名
    /// IDCardNum - 个人证件号
    /// mobile - 个人手机号（仅针对实名认证手机号）
    /// bankCardNum - 个人银行卡号
    /// </summary>
    [JsonPropertyName("psnEditableFields")]
    public string? PsnEditableFields { get; set; }
}
