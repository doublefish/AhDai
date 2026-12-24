using System;
using System.Collections.Generic;

namespace AhDai.Integration.Aliyun.Models.Oss;

/// <summary>
/// GetObjectUrlInput
/// </summary>
public class GetObjectUrlInput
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
    /// 指定文件传输的范围（Range，例如 bytes=0-9）
    /// </summary>
    public string? Range { get; set; }
    /// <summary>
    /// 多范围下载行为（x-oss-multi-range-behavior）
    /// </summary>
    public string? MultiRangeBehavior { get; set; }
    /// <summary>
    /// 如果指定的时间早于文件实际修改时间，则正常传输文件（If-Modified-Since）
    /// </summary>
    public DateTime? IfModifiedSince { get; set; }
    /// <summary>
    /// 如果传入参数中的时间等于或者晚于文件实际修改时间，则正常传输文件（If-Unmodified-Since）
    /// </summary>
    public DateTime? IfUnmodifiedSince { get; set; }
    /// <summary>
    /// 如果ETag值和OSS文件的ETag匹配，则正常传输文件（If-Match）
    /// </summary>
    public string? IfMatch { get; set; }
    /// <summary>
    /// 如果ETag值和OSS文件的ETag不匹配，则正常传输文件（If-None-Match）
    /// </summary>
    public string? IfNoneMatch { get; set; }
    /// <summary>
    /// 声明客户端支持的编码类型（Accept-Encoding，例如 gzip）
    /// </summary>
    public string? AcceptEncoding { get; set; }

    /// <summary>
    /// 链接有效期，单位为秒，范围 1 至 604800。
    /// </summary>
    public long Expiration { get; set; }
    /// <summary>
    /// 附加查询参数（如 response-content-disposition 等）
    /// </summary>
    public IDictionary<string, string?>? Parameters { get; set; }
}
