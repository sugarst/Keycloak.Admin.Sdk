# Keycloak Admin SDK 26.8.3

[中文](#中文) · [English](#english) · [Keycloak 26.8.3](https://github.com/keycloak/keycloak/releases/tag/26.8.3) · [Upstream migration notes](https://github.com/keycloak/keycloak/blob/26.8.3/docs/documentation/upgrading/topics/changes/changes-26_8_3.adoc)

## 发布与下载 / Downloads

[GitHub Release v26.8.3](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.3) · [NuGet 发布记录 / Publication record](publication.json) · [GitHub 附件清单 / Asset list](github-release.json)

| NuGet.org | 发布时间 / Published (UTC) |
| --- | --- |
| [Keycloak.Admin.Sdk 26.8.3](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.3) | 2026-12-25 05:39:15.767 |
| [Keycloak.Admin.Sdk.Protocols 26.8.3](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Protocols/26.8.3) | 2026-12-25 05:39:37.83 |
| [Keycloak.Admin.Sdk.Hosting 26.8.3](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Hosting/26.8.3) | 2026-12-25 05:39:52.81 |
| [Keycloak.Admin.Sdk.Platform 26.8.3](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Platform/26.8.3) | 2026-12-25 05:40:06.813 |

## 中文

维护者已将四个包手动上传至 NuGet.org。四个包均可搜索、可下载，已通过仓库签名和官方目录 SHA-512 校验。除 NuGet 添加的 `.signature.p7s` 外，包内每个文件都与 GitHub 附件逐字节一致，包括图标和中英文更新说明。请使用发布记录中的 `publishedPackageSha256` 核对 NuGet 下载件，使用 `candidatePackageSha256` 核对 GitHub 原包。

包元数据记录的是构建时的提交 `8a60f80b`。发布标签指向 `b5e56693`，其源码指纹与[原始验收清单](3e5f3a1a9031b52dd94348b625fb547c5f195999383e1af1c1866837aade4869.json)一致。清单中的 `published=false` 记录构建时的状态。

四个 SDK 包只面向 Keycloak **26.8.3**。开发及构建使用 .NET SDK 10.0.405。包之间的引用同步到 26.8.3，第三方依赖版本不变。固定的源码提交、OpenAPI 校验值和容器镜像摘要见[版本基线](../../../contracts/baseline.json)。

### 组织邀请

`OrganizationMember.InviteExistingUserAsync` 新增可选的 `clientId`，放在 `body` 与 `cancellationToken` 之间。请重新编译调用方。原先作为第四个位置参数传入的取消令牌须改成命名参数，或在它之前提供客户端 ID。用户 ID 仍通过表单字段 `id` 传递。

```csharp
using var form = new FormUrlEncodedContent(
    new Dictionary<string, string> { ["id"] = userId });

await sdk.OrganizationMember.InviteExistingUserAsync(
    realm, organizationId, form,
    clientId: "customer-portal",
    cancellationToken: ct);
```

这里的 `clientId` 是目标客户端的公开标识，SDK 将其作为 `client_id` 放进查询字符串。指定自定义客户端时，邀请接受后前往该客户端配置的主页。省略时，服务端选择 `account`，并根据该客户端允许的重定向地址检查组织 Redirect URL。建议显式指定已启用且配置好主页的客户端。测试使用真实 SMTP 接收器，分别检查无效客户端的 400 响应和有效客户端的投递及持久化。

### 权限和协议

| 调用场景 | 集成时要检查的条件 |
| --- | --- |
| 修改 Realm 默认或可选客户端作用域 | 需要 `manage-realm`。只有 `manage-clients` 的服务账号会收到 403。 |
| 在单个客户端上绑定或解绑作用域 | 调用者需同时具备客户端与目标作用域的管理权限。只授予单个客户端的管理权限不足以完成操作。 |
| 提交完整客户端或作用域对象 | 服务端也校验嵌套的 Protocol Mapper。更新前核实允许的 mapper 类型，避免把生效后的配置直接回写。 |
| 使用 SCIM 列表或搜索 | FGAP v2 按资源可见性过滤。只有 `query-users` 时，即使有匹配的用户，结果仍可能为空。 |
| 使用 PAR | 超长参数会触发 `400 invalid_request`。检查错误并修正输入。禁用 PAR 时，发现文档可以省略相关元数据。 |
| 使用 CIBA、设备授权 | CIBA 使用经过认证的客户端。两类请求都需遵守服务端参数长度限制。 |

### 验证范围

[源码审计](../../contracts/keycloak-26.8.3-alignment-audit.md)覆盖 520 个管理操作，含 415 个官方 OpenAPI 操作和 105 个源码补充操作。119 个模型按目标契约生成。FGAP v1、v2 和可选特性均在同一版服务上独立验证。FGAP v1 和兼容协议计划代表本版服务器提供的可选配置，服务器版本始终固定。

- [管理接口验收](../../contracts/full-live-acceptance.md) · [平台能力矩阵](../../contracts/platform-capability-matrix.md)
- [标准协议检查](../../contracts/application-protocol-workflows.md) · [兼容协议检查](../../contracts/application-protocol-legacy-workflows.md) · [复现命令](../../testing.md)

## English

The maintainer manually published all four packages to NuGet.org. Each package is searchable and downloadable. Repository signatures and catalog SHA-512 hashes were verified. All files, including the icon and bilingual notes, match the GitHub assets byte for byte except for the added `.signature.p7s`. Use `publishedPackageSha256` for NuGet downloads and `candidatePackageSha256` for GitHub downloads.

The package metadata records the build-time HEAD `8a60f80b`. The release tag points to `b5e56693`, whose source fingerprint matches the [original acceptance manifest](3e5f3a1a9031b52dd94348b625fb547c5f195999383e1af1c1866837aade4869.json). Its `published=false` value describes the build-time state.

All four packages target Keycloak **26.8.3** only. The build uses .NET SDK 10.0.405 with unchanged third-party dependency versions. The [baseline](../../../contracts/baseline.json) pins the source revision, OpenAPI checksum and server image digest.

### Calling the invitation API

Recompile callers of `OrganizationMember.InviteExistingUserAsync`. The new optional `clientId` argument precedes `cancellationToken`. If you supplied a cancellation token as the fourth argument, name it or pass the client ID before it. The example above sends the user ID in the form body and the public client ID as a `client_id` query parameter.

Use an enabled client with a configured home URL. Keycloak redirects invited users there after acceptance. When the parameter is omitted, Keycloak selects `account` and checks the organization's redirect URL against the client's valid redirect URIs. The SMTP workflow checks rejection of an unknown client and delivery and persistence for a valid invitation.

### Permissions and protocol behavior

- Changing realm-wide defaults or optional scopes requires `manage-realm`. When assigning or removing a client scope on a single client, the caller needs management rights on both resources.
- Full client and scope writes also validate embedded protocol mappers. Check the permitted types before sending a complete representation.
- SCIM list and search results respect resource visibility. Under FGAP v2 a `query-users` grant alone can yield an empty result for an existing user.
- Oversized PAR parameters return `400 invalid_request`. Discovery may omit PAR metadata when the feature is disabled. Authenticate clients for CIBA and respect server-side parameter limits for device authorization and CIBA.

The SDK exposes 520 Admin operations and 119 schemas. The core package and Protocols cover Managed and Linux Native AOT (`linux-musl-x64`). Hosting and Platform support Managed only. FGAP profiles and optional protocol plans all run against the same server version.
