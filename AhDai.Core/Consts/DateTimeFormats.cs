namespace AhDai.Core.Consts;

/// <summary>
/// DateTimeFormats
/// </summary>
public class DateTimeFormats
{
    /// <summary>
    /// 标准日期时间格式：yyyy-MM-dd HH:mm:ss
    /// </summary>
    public const string Standard = "yyyy-MM-dd HH:mm:ss";
    /// <summary>
    /// ISO 8601 UTC格式：yyyy-MM-ddTHH:mm:ssZ
    /// </summary>
    public const string Iso8601Utc = "yyyy-MM-ddTHH:mm:ssZ";
    /// <summary>
    /// ISO 8601 带时区偏移格式：yyyy-MM-ddTHH:mm:sszzz
    /// </summary>
    public const string Iso8601WithOffset = "yyyy-MM-ddTHH:mm:sszzz";
    /// <summary>
    /// ISO 8601 带时区偏移及毫秒格式：yyyy-MM-ddTHH:mm:ss.fffzzz
    /// </summary>
    public const string Iso8601WithOffsetMilliseconds = "yyyy-MM-ddTHH:mm:ss.fffzzz";
}
