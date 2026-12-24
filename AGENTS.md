# AhDai 开发规范

使用中文沟通。修改前先查看工作区状态，沿接口、实现、注册入口和调用方了解影响范围。保留用户已有改动，避免无关重构与格式化。

## 项目结构

解决方案入口为 `AhDai.slnx`。使用 .NET 10 SDK，具体目标框架和依赖以各项目的 `.csproj` 为准。

| 项目 | 目标框架 | 职责 |
| --- | --- | --- |
| `AhDai.Core` | net8.0、net10.0 | 公共模型、扩展方法、工具及 HTTP、Redis、RabbitMQ、JWT 等基础设施 |
| `AhDai.Integration` | net8.0、net10.0 | 引用 Core，按服务商组织第三方接口、配置、模型和协议实现 |
| `AhDai.Service` | net10.0 | 引用两个公共库，提供业务服务、配置提供程序及宿主共用的启动逻辑 |
| `AhDai.WebApi` | net10.0 | 引用 Service，负责控制器、中间件、鉴权、过滤器和 Swagger |
| `AhDai.WorkerService` | net10.0 | 引用 Service，运行后台任务 |

## 代码与兼容性

- 优先复用现有组件，保持项目依赖方向。两个公共库会打包为 NuGet，修改公开接口、模型、序列化字段及默认行为时兼顾仓库外的调用方。
- 各项目均启用可空引用类型、禁用隐式 using。沿用所在文件的命名空间、成员分组和缩进风格，补齐公开 API 的 XML 注释。注释重点说明协议约束、边界条件及特殊处理原因。
- I/O 优先使用 async/await，沿调用链传递已有的 CancellationToken。明确流的所有权，确保自行创建的资源在成功和异常路径都能释放。
- 公共库的代码和依赖需兼容两个目标框架。参考现有条件引用和条件编译处理 API 差异。未经要求不升级框架、依赖或包版本。
- 涉及 EF Core / SQL Server 时沿用已有数据访问方式，使用参数化查询，按业务边界处理事务。表结构变更需附迁移方案或 SQL 脚本。

## 服务注册与第三方集成

- 两个宿主都通过 `AhDai.Service/Startup.cs` 发现 `IStartup` 实现。共用注册从 `MyStartup.ConfigureServices` 查起，注意 Worker 传入的 `isWorker` 标志。
- 新增集成时参考同一服务商的 `I…Service`、实现、`Configs`、`Models`、`Providers` 和 `…ServiceCollectionExtensions`。在 Integration 定义配置接口，在 Service 的 `Providers/Integration` 实现宿主侧取值逻辑。
- 检查 `Add…Service` 扩展调用和 Service 程序集内的 `[Attributes.Service]` 反射注册，核对接口与依赖的生命周期。排查配置时同时检查 Options 绑定、租户分支和系统参数来源。
- HTTP 调用优先复用 `BaseService`、`IHttpClientFactory` 及现有序列化工具。签名相关修改要核对最终发送的路径、查询参数、请求头和正文，覆盖空值、中文及特殊字符。
- 两个宿主启动均需 `appsettings.secrets.json`，Worker 以程序输出目录为工作目录。使用本地配置或测试替身，勿提交密钥、证书、令牌或真实回调数据。检查请求日志和异常信息是否泄露敏感内容。

## 构建与验证

在仓库根目录执行，按改动范围选择命令。依赖已还原且未变化时可直接使用 `--no-restore`。

```powershell
dotnet --list-sdks
dotnet restore AhDai.slnx

# 修改公共库时编译全部目标框架，以 Integration 为例
dotnet build AhDai.Integration/AhDai.Integration.csproj --no-restore -v minimal

# 修改宿主时可单独编译对应项目
dotnet build AhDai.WebApi/AhDai.WebApi.csproj --no-restore -v minimal
dotnet build AhDai.WorkerService/AhDai.WorkerService.csproj --no-restore -v minimal

# 跨项目改动或发布前验证
dotnet build AhDai.slnx -c Release --no-restore -v minimal
```

- 修改代码后优先编译受影响项目，检查错误及相关警告。仅修改文档、注释或格式时可跳过编译。
- 当前解决方案没有独立测试项目。按改动提供可复现的验证步骤或运行相关测试。第三方调用优先用模拟 HTTP 响应、固定样例或离线测试，说明尚未验证的外部行为。
- Core 和 Integration 默认在构建时打包，部分项目的 XML 文档已纳入版本控制。构建前后核对 `git status --short` 与 `git diff`，避免混入无关生成物。

## 文件编码与行尾

- 仓库中同时存在 UTF-8 和旧版中文编码文件。修改前确认原编码、BOM 和行尾，出现乱码时先核实解码方式，避免整文件转码。
- 新建文本文件默认使用 UTF-8、CRLF。修改现有文件时保留原格式，检查改动是否引入混合行尾或无关空白差异。
