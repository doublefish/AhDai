namespace AhDai.Integration.Aliyun.Models.Oss;

/// <summary>
/// PutObjectAclInput
/// </summary>
public class PutObjectAclInput
{
    /// <summary>
    /// 地域
    /// </summary>
    public string Region { get; set; } = default!;
    /// <summary>
    /// 存储空间
    /// </summary>
    public string Bucket { get; set; } = default!;
    /// <summary>
    /// 目录
    /// </summary>
    public string Dir { get; set; } = default!;
    /// <summary>
    /// 文件名
    /// </summary>
    public string Name { get; set; } = default!;
    /// <summary>
    /// 文件版本Id
    /// </summary>
    public string? VersionId { get; set; }
    /// <summary>
    /// 访问权限
    /// </summary>
    public string Acl { get; set; } = default!;
}
