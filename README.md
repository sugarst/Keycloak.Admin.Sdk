# Keycloak.Admin.Sdk

简体中文 | [English](README.en.md)

面向 **.NET 10 / Native AOT** 的 Keycloak Admin REST API 客户端，本分支的固定目标是 **Keycloak 26.8.4**。主包引用 Microsoft.Extensions.Http **10.0.16** 和 Microsoft.Extensions.Http.Resilience **10.11.1**，使用源生成 JSON 元数据，默认关闭反射序列化。仓库固定 .NET SDK **10.0.405**。

**26.8.4.1 已发布至 NuGet.org** · [GitHub Release v26.8.4.1](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.4.1) · [发布核验记录](docs/releases/26.8.4.1/publication.json)

[SDK 26.8.4.1 发布说明](docs/releases/26.8.4.1/release-notes.md) · [Keycloak 26.8.4 中英文升级说明](docs/releases/26.8.4/release-notes.md)

SDK 26.8.4.1 保持公共 API 不变，Protocols 和 Hosting 要求 IdentityModel 8.26.0 或更高版本。

四个 SDK 包只面向本版服务端。新增 `GetAvailableClientScopesAsync` 和 `GetFederatedIdentityLinksAsync`。调用 `InviteExistingUserAsync` 的项目需重新编译，省略新增的 `clientId` 时请用命名参数传递 `cancellationToken`。

公开 API 仍可能调整。开发时可引用[核心项目](src/Keycloak.Admin.Sdk/Keycloak.Admin.Sdk.csproj)。

## 如何选择 NuGet 包

只需**管理用户和角色**时，安装主包即可。为 **ASP.NET Core 应用接入登录**时，优先选 Hosting。应用需要自行控制登录流程时，选 Protocols。

| NuGet 包 | 功能定位 | 适用场景 | Native AOT |
| --- | --- | --- | --- |
| [Keycloak.Admin.Sdk](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.4.1) | Admin REST API 与服务账号认证 | 在后台服务中开通用户账号、分配角色，或管理 Realm 和客户端。 | 已验证 `linux-musl-x64` |
| [Keycloak.Admin.Sdk.Protocols](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Protocols/26.8.4.1) | OAuth、OIDC 协议客户端、令牌交换、账户 API 和 SCIM | 为桌面应用实现 PKCE 登录，在微服务间交换令牌，或通过 SCIM 同步用户。 | 已验证 `linux-musl-x64` |
| [Keycloak.Admin.Sdk.Hosting](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Hosting/26.8.4.1) | ASP.NET Core 认证和会话集成 | 为 Web 应用接入 OIDC 单点登录和注销，在 API 中验证 JWT Bearer 令牌，或让应用作为 SAML 服务提供方接入单点登录。 | 仅托管运行时 |
| [Keycloak.Admin.Sdk.Platform](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Platform/26.8.4.1) | 统一控制管理接口和应用协议的功能开关 | 通过 Microsoft.FeatureManagement 分批启用功能，按需将开关评估结果发送到 Application Insights。 | 仅托管运行时 |

钱包与身份代理场景详见 [Protocols](src/Keycloak.Admin.Sdk.Protocols/README.md)，MCP 资源元数据配置详见 [Hosting](src/Keycloak.Admin.Sdk.Hosting/README.md)。

### 包依赖关系

箭头指向**直接依赖的包**。NuGet 会自动还原传递依赖。

```mermaid
flowchart TD
    H["Hosting<br/>ASP.NET Core 认证"]
    F["Platform<br/>功能开关"]
    P["Protocols<br/>身份协议"]
    A["Keycloak.Admin.Sdk<br/>管理接口"]
    H --> P
    F --> P
    P --> A
    style H fill:#ffedd5,stroke:#c2410c,color:#7c2d12,stroke-width:2px
    style F fill:#f3e8ff,stroke:#9333ea,color:#581c87,stroke-width:2px
    style P fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    style A fill:#dbeafe,stroke:#2563eb,color:#1e3a8a,stroke-width:2px
```

Hosting 和 Platform 都依赖 Protocols，Protocols 再依赖主包。若 ASP.NET Core 应用同时需要认证和统一功能开关，请**同时安装 Hosting 和 Platform**。直接引用的 SDK 包应保持版本一致。

功能开关控制应用可以发起哪些 SDK 调用。Keycloak 仍会校验调用方的权限。

## 快速开始

以下管理接口示例只需安装主包。

```shell
dotnet add package Keycloak.Admin.Sdk --version 26.8.4.1
```

先在 Keycloak 配置服务账号及目标 realm 的管理权限，再在 ASP.NET Core 或 Generic Host 中注册：

```csharp
using Keycloak.Admin.Sdk;
using Microsoft.Extensions.DependencyInjection;

var configuration = builder.Configuration;
builder.Services.AddKeycloakAdminSdk(options =>
{
    options.Server = new Uri("https://keycloak.example.com/auth/");
    options.AuthenticationRealm = "master";
    options.ClientId = "admin-service";
    options.ClientSecret = (_, ct) => ValueTask.FromResult(
        configuration["Keycloak:ClientSecret"]
        ?? throw new InvalidOperationException("Missing Keycloak client secret"));
});
```

在业务服务中注入客户端：

```csharp
using Keycloak.Admin.Sdk;

public sealed class UserService(IKeycloakAdminClient sdk)
{
    public Task<AdminResponse<List<UserRepresentation>>> GetUsersAsync(
        string realm, CancellationToken cancellationToken)
        => sdk.Users.GetUsersAsync(realm, first: 0, max: 20,
            cancellationToken: cancellationToken);
}
```

宿主应从安全配置源提供 `Keycloak:ClientSecret`。DI 容器管理 HTTP 客户端和 token provider 的生命周期，默认禁用自动重定向。认证 realm 与目标 realm 独立；`realm` 使用名称，客户端路径参数使用内部 UUID，而非 OIDC `clientId`。所有网络方法支持取消；分页直接采用服务端参数，不保证快照或总数。

在 Keycloak 26.8.4 中，为管理客户端分配 `kc-admin-api`。如果配置为可选 client scope，设置 `options.Token = new() { Scope = "kc-admin-api" };`。详见 [26.8.4 管理 scope](docs/authentication-and-errors.md#keycloak-2684-管理-scope)。

`IKeycloakAdminClient` 的资源入口返回 `IUsersApi` 等生成接口，便于业务测试替换。DI 同时支持接口和具体类型，同一名称解析到同一客户端实例，详见 [接口与测试替身](docs/authentication-and-errors.md#接口与测试替身)。

该 DI 入口默认注册底层客户端，不自动安装支持策略。需要在请求前限制稳定支持范围时，可先获取可信的服务端能力快照并通过 `options.Client.RequestPolicy` 配置策略，或使用异步的 `KeycloakSupportedClient.CreateAsync`。手动构造、已有 token 接入和策略初始化见 [认证与 DI](docs/authentication-and-errors.md) 和 [能力策略](docs/capability-policy.md)。

DI 入口 `AddKeycloakAdminSdk` 提供 `options.Resilience`，默认关闭。开启后，仅为无内容 GET/HEAD 提供瞬态重试、超时和独立读熔断；写请求与 Token POST 绕过该管道。配置、401 组合次数和异常约定见 [HTTP 弹性策略](docs/authentication-and-errors.md#http-弹性策略)。

## 客户端与功能开关

Platform 同包接入 Microsoft.FeatureManagement 及官方 Application Insights 评估遥测发布器，遥测默认关闭。Platform 面向 Managed，不声明 Native AOT 支持；主包和 Protocols 的 AOT 支持独立保留。接入见[遥测说明](docs/platform-application-insights.md)。

`new KeycloakAdminClient(...)` 提供底层 API 传输。需要在发送前限制支持范围时，使用 `KeycloakSupportedClient.CreateAsync`；统一宿主开关面使用 `Keycloak.Admin.Sdk.Platform` 的 `KeycloakPlatformHost.CreateAsync`。配置见 [能力策略](docs/capability-policy.md)、[平台开关面](docs/platform-feature-gate.md)，DI 见 [认证与错误处理](docs/authentication-and-errors.md)。

## 请求与响应约定

- 调用方释放 `HttpClient` 和 token provider。请求消费并释放传入的 `HttpContent`，每次调用须新建内容；`OpenStreamAsync` 的返回值由调用方释放。
- 常规响应保留状态码、Location、header、原始内容和可选强类型 `Body`；`HasBody` 区分空响应。Location 不会被自动跟随。
- DTO 的 null 属性默认省略，false、0、空集合会发送。显式 JSON null、动态载荷和自定义源生成模型可通过 `SendAsync` / `SendJsonAsync` 提交；媒体类型示例见 [特殊契约](docs/contracts/six-path-fixes.md)。
- 更新时应构造明确的请求，避免回写只读字段、掩码密钥或 brief 数据。更新已启用授权服务的客户端时，传入 `authorizationServicesEnabled=true` 以保留该设置。
- HTTP 错误抛出 `KeycloakAdminException`；401 恢复默认关闭，可显式开启一次安全读取重放。写入超时后的结果可能未知。详细规则见 [认证与错误处理](docs/authentication-and-errors.md)。

## Keycloak 26.8.4 能力边界

本分支以两种独立矩阵维护支持范围：[Admin API 操作矩阵](docs/contracts/admin-api-support-matrix.tsv)，以及包含 80 个上游功能开关、52 个应用能力族的[全能力矩阵](docs/contracts/platform-capability-matrix.md)。应用可调用能力按固定版本和运行模式独立验收；部署、数据库、多集群、服务端界面和 Java SPI 的责任边界见[实施说明](docs/full-platform-coverage.md)。下述 522 项覆盖只属于 Admin API。

标准协议、兼容协议和管理接口分别在目标镜像上验证。各运行模式的实际通过数见[标准协议验收](docs/contracts/application-protocol-workflows.md)、[兼容协议验收](docs/contracts/application-protocol-legacy-workflows.md)和[管理接口验收](docs/contracts/full-live-acceptance.md)。

主包按 HTTP 方法 + 路径生成了 522 项 Admin API 操作。已纳入支持范围的功能包括 realm、用户、组、角色、客户端、客户端作用域、身份提供方、认证流程、授权策略、组织、工作流及管理控制台扩展等。实际可用范围还取决于声明的 FGAP 路线、服务器功能配置和账号权限。

| 范围 | 操作数 | 验证 |
| --- | --- | --- |
| 完整生成契约 | 522 | 每项独立功能契约单测 |
| `fgap-v2-stable`（默认） | 480 | 托管及 Linux Native AOT 真实业务验收 |
| `fgap-v1-compat` | 494 | 托管及 Linux Native AOT 真实业务验收 |

以下接口不计入两条正式路线的默认验收范围；非 Stable 功能通过独立计划按环境逐项验证：

| Keycloak 功能 | 阶段 | 操作数 | 独立支持范围 |
| --- | --- | ---: | --- |
| `oid4vc-vci` | Preview | 7 | v2 路线 Managed／Linux Native AOT 独立验证；需逐功能 Preview 许可与宿主开关 |
| `ssf` | Experimental | 19 | v2 路线 Managed／Linux Native AOT 独立验证；需逐功能 Experimental 许可与宿主开关 |
| `client-types` | Experimental | 2 | v2 路线 Managed／Linux Native AOT 独立验证；默认关闭，需 schema 2 显式许可和宿主开关 |

schema 2 支持 Managed、NativeAot 和 Portable 验证配置。托管可使用 Platform 的快照或微软引擎；Native AOT 使用主包 `KeycloakFeatureSnapshotGate`，不引用 Platform。开关不能覆盖版本、阶段或证据拒绝。旧配置保持同时要求托管和 AOT 证据。接入见[能力策略](docs/capability-policy.md#按运行环境开放schema-2)；独立验证、晋升与最后的灰度开关见[非 Stable 功能流程](docs/non-stable-feature-lifecycle.md)。

默认 v2 路线另外排除 14 个 FGAP v1 专用接口；这些接口已在 v1 兼容路线上通过验收。**生成方法存在不等于 SDK 承诺支持该接口**：使用 `KeycloakSupportedClient.CreateAsync` 可在发送请求前执行版本、成熟度、路线、服务器功能及验证状态检查。直接构造 `KeycloakAdminClient` 提供底层传输，不自动应用支持策略。

主包覆盖 Keycloak 26.8.4 Admin API。OAuth/OIDC、Account、SCIM、Client Admin API v2 等由 Protocols／Hosting 模块提供，分别取证和晋升。控制台静态资源及第三方 SPI 由服务端承担。验收结论以固定版本、运行模式和已测试配置为限。

逐接口状态及排除原因见 [支持矩阵](docs/contracts/admin-api-support-matrix.tsv)，分类汇总见 [验证索引](docs/contracts/admin-api-validation-list.md)，实测环境和证据见 [真实验收](docs/contracts/full-live-acceptance.md)。支持策略的接入方式见 [能力策略](docs/capability-policy.md)。

## 开发与验证

从仓库根目录执行；真实服务及容器原生验证需要 Docker：

```shell
dotnet run --file tools/Verify.cs -- --skip-native-publish # 构建、单测与覆盖率
dotnet run --file tools/Verify.cs -- --native-container    # 另做 Linux Native AOT 验证
dotnet run --file local/keycloak/Service.cs                # 启动本地 Keycloak + PostgreSQL
```

本地控制台：<http://127.0.0.1:18080/admin/>，默认用户 `admin`，随机密码保存在生成的 `local/keycloak/.env`。数据库持久化、服务命令见 [本地环境](local/keycloak/README.md)；测试入口与报告见 [测试说明](docs/testing.md)。不带参数的 `Verify.cs` 验证当前平台原生程序，所需编译工具见测试说明。

## 示例

- [使用 Keycloakify 和 React 自定义登录主题](samples/keycloakify-login-theme/README.md) · 独立运行的 Keycloak 26.8.1 示例，无需 .NET SDK。

## 文档

- [架构与契约来源](docs/architecture.md)
- [项目图标](src/Branding/icons/)
- [版本变更](CHANGELOG.md) · [发布记录与保存规则](docs/releases/README.md)
- [支持路线](docs/contracts/admin-api-routing.md) · [接口验证索引](docs/contracts/admin-api-validation-list.md)
- [端点与源码](docs/contracts/endpoint-inventory.md) · [源码对齐审计](docs/contracts/keycloak-26.8.4-alignment-audit.md)

[Apache License 2.0](LICENSE)；契约来源及归属见 [第三方说明](THIRD_PARTY_NOTICES.md)。

工程整理与测试分层见 [preview.3 工程结构](docs/project-architecture.md)。
