using AhDai.Core.Consts;
using AhDai.Core.Extensions;
using AhDai.Core.Infrastructure.Redis;
using AhDai.Core.Utils;
using AhDai.Integration.Abstractions;
using AhDai.Integration.Aliyun.Configs;
using AhDai.Integration.Aliyun.Models.Oss;
using AhDai.Integration.Aliyun.Providers;
using AhDai.Integration.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AhDai.Integration.Aliyun;

/// <summary>
/// AliyunOssService
/// </summary>
[Attributes.Service()]
internal class AliyunOssService(IBaseRedisService redisService, IRedisKeyBuilder redisKeyBuilder, IAliyunOssConfigProvider configProvider, IHttpClientFactory httpClientFactory)
    : BaseService<AliyunOssConfig, IAliyunOssConfigProvider>(configProvider, httpClientFactory)
    , IAliyunOssService
{
    readonly IBaseRedisService _redisService = redisService;
    readonly IRedisKeyBuilder _redisKeyBuilder = redisKeyBuilder;

    const string SignatureVersion = "OSS4-HMAC-SHA256";
    const string UnsignedPayload = "UNSIGNED-PAYLOAD";
    const string CallbackPublicKeyUrl = "https://gosspublic.alicdn.com/callback_pub_key_v1.pem";
    const string CallbackPublicKeyHttpUrl = "http://gosspublic.alicdn.com/callback_pub_key_v1.pem";

    readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    protected override string ServiceName => "阿里云对象存储";


    protected string GetContentType(string extension)
    {
        ContentTypeProvider.TryGetContentType(extension, out var contentType);
        return contentType ?? "application/octet-stream";
    }

    public async Task<PolicyTokenOutput> GeneratePolicyTokenAsync(PolicyTokenInput input)
    {
        var config = await GetConfigAsync();
        var policyConfig = new PolicyConfig()
        {
            Expiration = input.Expiration.ToUniversalTime().ToString(DateTimeFormats.Iso8601MillisecondsUtc),
            Conditions = []
        };
        policyConfig.Conditions.Add(["content-length-range", 0, input.MaxLength]);
        policyConfig.Conditions.Add(["starts-with", "$key", input.KeyPrefix]);
        if (input.ContentTypes != null && input.ContentTypes.Length > 0)
        {
            policyConfig.Conditions.Add(["in", "$content-type", input.ContentTypes]);
        }

        var callback = new Dictionary<string, object>()
        {
            ["callbackUrl"] = input.CallbackUrl,
            //["callbackHost"]= "",
            ["callbackBody"] = $"{{\"region\":\"{input.Region}\",\"bucket\":${{bucket}},\"name\":\"{input.Name}\",\"object\":${{object}},\"mimeType\":${{mimeType}},\"length\":${{size}},\"hash\":\"{input.Hash}\",\"width\":${{imageInfo.width}},\"height\":${{imageInfo.height}},\"test\":1}}",
            ["callbackSNI"] = true,
            ["callbackBodyType"] = "application/json",
        };
        var callbackBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonUtil.Serialize(callback)));

        var policy = JsonUtil.Serialize(policyConfig);
        var policyBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(policy));
        using var sha1 = new HMACSHA1(Encoding.UTF8.GetBytes(config.AccessKeySecret));
        var signature = Convert.ToBase64String(sha1.ComputeHash(Encoding.UTF8.GetBytes(policyBase64)));

        var host = AliyunOssHelper.GetHost(input.Region, input.Bucket);
        return new PolicyTokenOutput()
        {
            AccessKeyId = config.AccessKeyId,
            Host = host,
            Policy = policyBase64,
            Signature = signature,
            Callback = callbackBase64,
        };
    }

    public async Task<UploadCallbackOutput> UploadCallbackAsync(HttpContext httpContext)
    {
        var request = httpContext.Request;
        var cancellationToken = httpContext.RequestAborted;

        //_logger.LogInformation("请求头：{Headers}", JsonUtil.Serialize(request.Headers));
        var body = await request.ReadBodyAsync();
        //_logger.LogInformation("请求内容：{Body}", body);

        var authorization = request.Headers.Authorization.FirstOrDefault() ?? throw new ArgumentException("未读取到：Authorization");

        var publicKeyUrlBase64 = request.Headers["x-oss-pub-key-url"].FirstOrDefault() ?? throw new ArgumentException("未读取到：x-oss-pub-key-url");
        var publicKeyUrl = Encoding.ASCII.GetString(Convert.FromBase64String(publicKeyUrlBase64));

        // 校验公钥地址
        if (publicKeyUrl != CallbackPublicKeyUrl && publicKeyUrl != CallbackPublicKeyHttpUrl) throw new ArgumentException("无效的OSS回调公钥地址");

        string pem;

        var rdb = _redisService.GetDatabase();
        var cacheKey = _redisKeyBuilder.Build("AliyunOss:CallbackPublicKey:v1");
        var cachedPem = await rdb.StringGetAsync(cacheKey);
        if (cachedPem.HasValue)
        {
            pem = cachedPem.ToString();
        }
        else
        {
            var client = CreateHttpClient();
            client.Timeout = TimeSpan.FromSeconds(3);
            client.MaxResponseContentBufferSize = 16 * 1024;

            var response = await ExecuteAsync(client, client => client.GetAsync(CallbackPublicKeyUrl, cancellationToken), cancellationToken);
            response.EnsureSuccessStatusCode();

            pem = await response.Content.ReadAsStringAsync(cancellationToken);
            await rdb.StringSetAsync(cacheKey, cachedPem, TimeSpan.FromDays(1));
        }

        var data = $"{request.Path.Value}{request.QueryString.Value ?? ""}\n{body}";

        var res = AliyunOssHelper.VerifySignature(pem, data, authorization);
        if (!res) throw new ArgumentException("验签失败");

        if (!cachedPem.HasValue)
        {
            await rdb.StringSetAsync(cacheKey, pem, TimeSpan.FromDays(1));
        }

        var json = body.Replace("\"width\":,", "\"width\":null,").Replace("\"height\":,", "\"height\":null,");
        return JsonUtil.Deserialize<UploadCallbackOutput>(json) ?? throw new ArgumentException($"响应内容反序列化失败=>{body}");
    }

    public async Task PutObjectAsync(PutObjectInput input)
    {
        Stream stream;
        if (!string.IsNullOrEmpty(input.FilePath))
        {
            if (!File.Exists(input.FilePath) || Directory.Exists(input.FilePath)) throw new ArgumentException($"无效的文件地址：{input.FilePath}");
            stream = File.OpenRead(input.FilePath);
        }
        else if (input.Stream != null)
        {
            stream = input.Stream;
        }
        else
        {
            throw new ArgumentException("FilePath 和 Stream 不可同时为空");
        }

        var exntesion = Path.GetExtension(input.Name);
        var contentType = GetContentType(exntesion);

        var content = new StreamContent(stream);
        if (stream.CanSeek)
        {
            content.Headers.ContentLength = stream.Length;
            if (input.EnableMD5)
            {
                stream.Position = 0;
                content.Headers.ContentMD5 = await MD5.HashDataAsync(stream);
                stream.Position = 0;
            }
        }

        content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline");

        await SendAsync(HttpMethod.Put, EncodeObjectKey(GetObjectKey(input.Dir, input.Name)), input.Region, input.Bucket, content);
    }

    public async Task<string> GetObjectUrlAsync(GetObjectUrlInput input)
    {
        var config = await GetConfigAsync();
        var time = DateTime.UtcNow;
        var date = AliyunOssHelper.GetDate(time);
        var timestamp = AliyunOssHelper.GetTimestamp(time);

        var headers = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Range"] = input.Range,
            ["x-oss-multi-range-behavior"] = input.MultiRangeBehavior,
            ["If-Modified-Since"] = input.IfModifiedSince?.ToUniversalTime().ToString(DateTimeFormats.Rfc1123),
            ["If-Unmodified-Since"] = input.IfUnmodifiedSince?.ToUniversalTime().ToString(DateTimeFormats.Rfc1123),
            ["If-Match"] = input.IfMatch,
            ["If-None-Match"] = input.IfNoneMatch,
            ["Accept-Encoding"] = input.AcceptEncoding,
        };

        var query = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["x-oss-signature-version"] = SignatureVersion,
            ["x-oss-date"] = timestamp,
            ["x-oss-expires"] = input.Expiration.ToString(),
            ["x-oss-credential"] = $"{config.AccessKeyId}/{AliyunOssHelper.GetScope(date, input.Region)}",
        };
        if (input.Parameters != null)
        {
            foreach (var kvp in input.Parameters)
            {
                query[kvp.Key] = kvp.Value;
            }
        }

        AliyunOssHelper.NormalizeHeaders(headers);

        var additionalHeaderNames = AliyunOssHelper.GetAdditionalHeaderNames(headers);
        if (additionalHeaderNames.Count > 0)
        {
            var additionalHeaderNameString = string.Join(';', additionalHeaderNames);
            query.Add("x-oss-additional-headers", additionalHeaderNameString);
        }

        var sign = Sign(config, HttpMethod.Get, GetObjectKey(input.Dir, input.Name), time, input.Region, input.Bucket, query, headers);
        query.Add("x-oss-signature", sign.Signature);
        return AliyunOssHelper.BuildCanonicalQueryString(query);
    }

    public async Task PutObjectAclAsync(PutObjectAclInput input)
    {
        var headers = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["x-oss-object-acl"] = input.Acl
        };

        var query = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["acl"] = null
        };
        if (!string.IsNullOrEmpty(input.VersionId))
        {
            query.Add("versionId", input.VersionId);
        }

        await SendAsync(HttpMethod.Put, EncodeObjectKey(GetObjectKey(input.Dir, input.Name)), input.Region, input.Bucket, content: null, query, headers);
    }

    public async Task<CopyObjectOutput> CopyObjectAsync(CopyObjectInput input)
    {
        var copySource = $"/{input.SourceBucket}/{GetObjectKey(input.SourceDir, input.SourceName)}";
        if (!string.IsNullOrEmpty(input.SourceVersionId))
        {
            copySource += $"?versionId={input.SourceVersionId}";
        }

        var headers = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["x-oss-forbid-overwrite"] = input.ForbidOverwrite?.ToString().ToLowerInvariant(),
            ["x-oss-copy-source"] = copySource,
            ["x-oss-copy-source-if-match"] = input.CopySourceIfMatch,
            ["x-oss-copy-source-if-none-match"] = input.CopySourceIfNoneMatch,
            ["x-oss-copy-source-if-unmodified-since"] = input.CopySourceIfUnmodifiedSince?.ToUniversalTime().ToString(DateTimeFormats.Rfc1123),
            ["x-oss-copy-source-if-modified-since"] = input.CopySourceIfModifiedSince?.ToUniversalTime().ToString(DateTimeFormats.Rfc1123),
            ["x-oss-metadata-directive"] = input.MetadataDirective,
            ["x-oss-server-side-encryption"] = input.ServerSideEncryption,
            ["x-oss-server-side-encryption-key-id"] = input.ServerSideEncryptionKeyId,
            ["x-oss-object-acl"] = input.ObjectAcl,
            ["x-oss-storage-class"] = input.StorageClass,
            ["x-oss-tagging"] = input.Tagging,
            ["x-oss-tagging-directive"] = input.TaggingDirective,
            ["x-oss-object-worm-mode"] = input.ObjectWormMode,
            ["x-oss-object-worm-retain-until-date"] = input.ObjectWormRetainUntilDate?.ToUniversalTime().ToString(DateTimeFormats.Iso8601MillisecondsUtc),
        };

        if (input.Headers != null)
        {
            foreach (var kvp in input.Headers)
            {
                headers[kvp.Key] = kvp.Value;
            }
        }

        var res = await SendAsync(HttpMethod.Put, EncodeObjectKey(GetObjectKey(input.Dir, input.Name)), input.Region, input.Bucket, content: null, query: null, headers);
        return XmlUtil.Deserialize<CopyObjectOutput>(res) ?? throw new ArgumentException($"请求{ServiceName}返回数据反序列化失败，请联系管理员");
    }


    async Task<string> SendAsync(HttpMethod method, string url, string region, string bucket, HttpContent? content = null, SortedDictionary<string, string?>? query = null, SortedDictionary<string, string?>? headers = null)
    {
        var config = await GetConfigAsync();
        var time = DateTime.UtcNow;
        var date = AliyunOssHelper.GetDate(time);
        var timestamp = AliyunOssHelper.GetTimestamp(time);

        headers ??= new SortedDictionary<string, string?>(StringComparer.Ordinal);

        headers.Add("Date", time.ToString(DateTimeFormats.Rfc1123));
        headers.Add("x-oss-content-sha256", UnsignedPayload);
        headers.Add("x-oss-date", timestamp);

        if (content != null)
        {
            foreach (var header in content.Headers)
            {
                headers.Add(header.Key, header.Value.FirstOrDefault() ?? "");
            }
        }

        AliyunOssHelper.NormalizeHeaders(headers);

        var sign = Sign(config, method, url, time, region, bucket, query, headers);
        var authorization = $"{SignatureVersion} Credential={config.AccessKeyId}/{AliyunOssHelper.GetScope(date, region)}";
        if (!string.IsNullOrEmpty(sign.AdditionalHeaders))
        {
            authorization += $",AdditionalHeaders={sign.AdditionalHeaders}";
        }
        authorization += $",Signature={sign.Signature}";

        var queryString = AliyunOssHelper.BuildCanonicalQueryString(query);

        var host = AliyunOssHelper.GetHost(region, bucket);
        var client = CreateHttpClient(host);
        client.Timeout = TimeSpan.FromMinutes(30);
        var request = new HttpRequestMessage(method, string.IsNullOrEmpty(queryString) ? url : $"{url}?{queryString}");
        request.Headers.TryAddWithoutValidation("Authorization", authorization);
        foreach (var header in headers)
        {
            if (header.Key.StartsWith("Content-")) continue;
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        request.Headers.ExpectContinue = true;
        request.Content = content;
        var response = await ExecuteAsync(client, client => client.SendAsync(request));
        var res = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode) throw new ArgumentException($"请求{ServiceName}发生异常，请联系管理员=>{res}");
        return res;
    }


    static string GetObjectKey(string? dir, string name) => string.IsNullOrEmpty(dir) ? name : $"{dir.TrimEnd('/')}/{name}";

    static string EncodeObjectKey(string objectKey) => string.Join("/", objectKey.Split('/').Select(Uri.EscapeDataString));

    static SignOutput Sign(AliyunOssConfig config, HttpMethod method, string url, DateTime time, string region, string bucket, SortedDictionary<string, string?>? query, SortedDictionary<string, string?>? headers)
    {
        var date = AliyunOssHelper.GetDate(time);
        var timestamp = AliyunOssHelper.GetTimestamp(time);
        var scope = AliyunOssHelper.GetScope(date, region);

        var additionalHeaderNames = AliyunOssHelper.GetAdditionalHeaderNames(headers);
        var additionalHeaderNameString = string.Join(';', additionalHeaderNames);
        var canonicalheaderString = AliyunOssHelper.BuildCanonicalHeaders(headers, additionalHeaderNames);
        var canonicalQueryString = AliyunOssHelper.BuildCanonicalQueryString(query);
        var canonicalRequestString = string.Join("\n", method.Method.ToUpper(), $"/{bucket}/{url}", canonicalQueryString, canonicalheaderString, additionalHeaderNameString, UnsignedPayload);
        Console.WriteLine("canonicalRequest: {0}", canonicalRequestString);
        var canonicalRequestHashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequestString));
        var canonicalRequest = Utils.StringUtils.ConvertToHexString(canonicalRequestHashBytes);
        var dataToSign = $"{SignatureVersion}\n{timestamp}\n{scope}\n{canonicalRequest}";
        Console.WriteLine("dataToSign: {0}", dataToSign);
        var signature = ComputeSignature(dataToSign, date, region, config.AccessKeySecret);

        return new SignOutput()
        {
            AdditionalHeaders = additionalHeaderNameString,
            Signature = signature,
        };
    }

    static string ComputeSignature(string data, string date, string region, string accessKeySecret)
    {
        var dateKey = HMACSHA256.HashData(Encoding.UTF8.GetBytes("aliyun_v4" + accessKeySecret), Encoding.UTF8.GetBytes(date));
        var regionKey = HMACSHA256.HashData(dateKey, Encoding.UTF8.GetBytes(region));
        var serviceKey = HMACSHA256.HashData(regionKey, Encoding.UTF8.GetBytes("oss"));
        var signingkey = HMACSHA256.HashData(serviceKey, Encoding.UTF8.GetBytes("aliyun_v4_request"));
        var result = HMACSHA256.HashData(signingkey, Encoding.UTF8.GetBytes(data));
        return Utils.StringUtils.ConvertToHexString(result);
    }


}
