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
    /// ISO 8601 UTC格式：yyyy-MM-dd'T'HH:mm:ss'Z'
    /// </summary>
    public const string Iso8601Utc = "yyyy-MM-dd'T'HH:mm:ss'Z'";
    /// <summary>
    /// ISO 8601 毫秒级 UTC格式：yyyy-MM-dd'T'HH:mm:ss.fff'Z'
    /// </summary>
    public const string Iso8601MillisecondsUtc = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    /// <summary>
    /// ISO 8601 带时区偏移格式：yyyy-MM-dd'T'HH:mm:sszzz
    /// </summary>
    public const string Iso8601WithOffset = "yyyy-MM-dd'T'HH:mm:sszzz";
    /// <summary>
    /// ISO 8601 毫秒级 带时区偏移格式：yyyy-MM-dd'T'HH:mm:ss.fffzzz
    /// </summary>
    public const string Iso8601MillisecondsWithOffset = "yyyy-MM-dd'T'HH:mm:ss.fffzzz";

    /// <summary>
    /// RFC 1123 格式（UTC）：ddd, dd MMM yyyy HH:mm:ss GMT
    /// </summary>
    public const string Rfc1123 = "r";
}
