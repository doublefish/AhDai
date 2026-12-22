using AhDai.Integration.Abstractions;
using AhDai.Integration.Aliyun.Configs;
using AhDai.Integration.Aliyun.Models.Oss;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace AhDai.Integration.Aliyun;

/// <summary>
/// IAliyunOssService
/// </summary>
public interface IAliyunOssService : IBaseService<AliyunOssConfig>
{
    /// <summary>
    /// 生成PolicyToken
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<PolicyTokenOutput> GeneratePolicyTokenAsync(PolicyTokenInput input);

    /// <summary>
    /// 上传回调
    /// </summary>
    /// <param name="httpContext"></param>
    /// <returns></returns>
    Task<UploadCallbackOutput> UploadCallbackAsync(HttpContext httpContext);

    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task PutObjectAsync(PutObjectInput input);

    /// <summary>
    /// 获取文件链接
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<string> GetObjectUrlAsync(GetObjectUrlInput input);

    /// <summary>
    /// 修改文件的访问权限
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task PutObjectAclAsync(PutObjectAclInput input);

    /// <summary>
    /// 拷贝文件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<CopyObjectOutput> CopyObjectAsync(CopyObjectInput input);
}
