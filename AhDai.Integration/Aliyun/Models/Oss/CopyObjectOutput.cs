using System;
using System.Xml.Serialization;

namespace AhDai.Integration.Aliyun.Models.Oss;

/// <summary>
/// CopyObjectOutput
/// </summary>
[XmlRoot("CopyObjectResult")]
public class CopyObjectOutput
{
    /// <summary>
    /// 目标文件的ETag值
    /// </summary>
    [XmlElement("ETag")]
    public string ETag { get; set; } = default!;
    /// <summary>
    /// 目标文件的最后修改时间
    /// </summary>
    [XmlElement("LastModified")]
    public DateTime? LastModified { get; set; }
}
