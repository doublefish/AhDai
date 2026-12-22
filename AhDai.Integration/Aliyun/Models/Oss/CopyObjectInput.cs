using System;
using System.Collections.Generic;

namespace AhDai.Integration.Aliyun.Models.Oss;

/// <summary>
/// CopyObjectInput
/// </summary>
public class CopyObjectInput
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
    /// 是否禁止覆盖同名目标文件（x-oss-forbid-overwrite）
    /// 未指定x-oss-forbid-overwrite或者指定x-oss-forbid-overwrite为false时，表示允许覆盖同名目标Object。
    /// 指定x-oss-forbid-overwrite为true时，表示禁止覆盖同名Object。
    /// </summary>
    public bool? ForbidOverwrite { get; set; }
    /// <summary>
    /// 源存储空间
    /// </summary>
    public string SourceBucket { get; set; } = default!;
    /// <summary>
    /// 源目录
    /// </summary>
    public string SourceDir { get; set; } = default!;
    /// <summary>
    /// 源文件名
    /// </summary>
    public string SourceName { get; set; } = default!;
    /// <summary>
    /// 源文件版本ID
    /// </summary>
    public string? SourceVersionId { get; set; }
    /// <summary>
    /// 如果源Object的ETag值和您提供的ETag相等，则执行拷贝操作（x-oss-copy-source-if-match）
    /// </summary>
    public string? CopySourceIfMatch { get; set; }
    /// <summary>
    /// 如果源Object的ETag值和您提供的ETag不相等，则执行拷贝操作（x-oss-copy-source-if-none-match）
    /// </summary>
    public string? CopySourceIfNoneMatch { get; set; }
    /// <summary>
    /// 如果指定的时间等于或者晚于文件实际修改时间，则正常拷贝文件（x-oss-copy-source-if-unmodified-since）
    /// </summary>
    public DateTime? CopySourceIfUnmodifiedSince { get; set; }
    /// <summary>
    /// 如果指定的时间早于文件实际修改时间，则正常拷贝文件（x-oss-copy-source-if-modified-since）
    /// </summary>
    public DateTime? CopySourceIfModifiedSince { get; set; }
    /// <summary>
    /// 指定如何设置目标Object的元数据：COPY / REPLACE（x-oss-metadata-directive）
    /// COPY（默认值）：复制源Object的元数据到目标Object。
    /// OSS不会复制源Object的x-oss-server-side-encryption属性配置到目标Object。目标Object的服务端加密编码方式取决于当前拷贝操作是否指定了x-oss-server-side-encryption。
    /// REPLACE：忽略源Object的元数据，直接采用请求中指定的元数据。
    /// </summary>
    public string? MetadataDirective { get; set; }
    /// <summary>
    /// 指定OSS创建目标Object时，服务端使用熵编码加密算法：AES256 、KMS（x-oss-server-side-encryption）
    /// </summary>
    public string? ServerSideEncryption { get; set; }
    /// <summary>
    /// KMS托管的用户主密钥ID（x-oss-server-side-encryption-key-id）
    /// 该参数仅在x-oss-server-side-encryption为KMS时有效。
    /// </summary>
    public string? ServerSideEncryptionKeyId { get; set; }
    /// <summary>
    /// 指定Object的访问权限：default / private / public-read / public-read-write（x-oss-object-acl）
    /// </summary>
    public string? ObjectAcl { get; set; }
    /// <summary>
    /// 指定Object的存储类型：Standard / IA / Archive / ColdArchive / DeepColdArchive（x-oss-storage-class）
    /// </summary>
    public string? StorageClass { get; set; }
    /// <summary>
    /// 指定Object的对象标签，可同时设置多个标签，例如TagA=A&amp;TagB=B（x-oss-tagging）
    /// </summary>
    public string? Tagging { get; set; }
    /// <summary>
    /// 指定如何设置目标Object的对象标签：Copy / Replace（x-oss-tagging-directive）
    /// Copy（默认值）：复制源Object的对象标签到目标 Object。
    /// Replace：忽略源Object的对象标签，直接采用请求中指定的对象标签。
    /// </summary>
    public string? TaggingDirective { get; set; }
    /// <summary>
    /// 指定目标Object的保留策略模式：COMPLIANCE。仅当目标Bucket已开启对象级别保留策略（ObjectWorm）时有效（x-oss-object-worm-mode）
    /// </summary>
    public string? ObjectWormMode { get; set; }
    /// <summary>
    /// 指定目标Object的保留截止日期，格式为ISO 8601时间。仅当目标Bucket已开启对象级别保留策略（ObjectWorm）时有效。（x-oss-object-worm-retain-until-date）
    /// </summary>
    public DateTime? ObjectWormRetainUntilDate { get; set; }
    /// <summary>
    /// 额外请求头（例如自定义元数据 x-oss-meta-*）
    /// </summary>
    public IDictionary<string, string?>? Headers { get; set; }
}
