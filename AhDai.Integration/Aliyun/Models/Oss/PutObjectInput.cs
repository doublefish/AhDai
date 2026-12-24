using System.IO;

namespace AhDai.Integration.Aliyun.Models.Oss;

/// <summary>
/// PutObjectInput
/// </summary>
public class PutObjectInput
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
    /// 本地文件路径（与 Stream 二选一）
    /// </summary>
    public string? FilePath { get; set; }
    /// <summary>
    /// 文件流（与 FilePath 二选一）。从当前位置上传到末尾，由调用方负责释放。
    /// </summary>
    public Stream? Stream { get; set; }
    /// <summary>
    /// 计算上传内容的 MD5。不可定位的流会先缓冲，超过 64 KB 时使用临时文件。
    /// </summary>
    public bool EnableMD5 { get; set; }
}
