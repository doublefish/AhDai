using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace AhDai.Core.Utils;

/// <summary>
/// XmlHelper
/// </summary>
public static class XmlUtil
{
    /// <summary>
    /// 预定义高性能、去 BOM 头的 UTF-8 编码，彻底绝育多余的字节开销
    /// </summary>
    static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

    /// <summary>
    /// XML 序列化
    /// </summary>
    /// <typeparam name="T">待序列化的目标强类型</typeparam>
    /// <param name="obj">数据对象实例</param>
    /// <param name="omitXmlDeclaration">是否省略顶部的 XML 声明（如 &lt;?xml version="1.0"?&gt;）</param>
    /// <param name="indent">是否开启美化排版换行缩进（默认 false 压缩传输，高并发推荐）</param>
    /// <returns>序列化后的标准 XML 字符串</returns>
    public static string Serialize<T>(T obj, bool omitXmlDeclaration = false, bool indent = false)
    {
        if (obj == null) return string.Empty;

        using var stringWriter = new Utf8StringWriter();

        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = omitXmlDeclaration,
            Indent = indent,
            Encoding = Utf8NoBom,
            NewLineChars = "\r\n",
            //CheckCharacters = false
        };

        using (var xmlWriter = XmlWriter.Create(stringWriter, settings))
        {
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);

            XmlSerializerCache<T>.Serializer.Serialize(xmlWriter, obj, namespaces);
        }

        return stringWriter.ToString();
    }

    /// <summary>
    /// XML 反序列化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="xml"></param>
    /// <returns></returns>
    public static T? Deserialize<T>(string xml)
    {
        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader, new XmlReaderSettings()
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });

        return (T?)XmlSerializerCache<T>.Serializer.Deserialize(reader);
    }

    /// <summary>
    /// XML 序列化器缓存
    /// </summary>
    static class XmlSerializerCache<T>
    {
        public static readonly XmlSerializer Serializer = new(typeof(T));
    }

    /// <summary>
    /// UTF-8 StringWriter
    /// </summary>
    sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Utf8NoBom;
    }
}
