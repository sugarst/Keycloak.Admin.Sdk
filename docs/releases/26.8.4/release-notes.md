# Keycloak Admin SDK 26.8.4

## 中文

四个系列包统一为 `26.8.4`，只面向 Keycloak **26.8.4**。从 SDK 26.8.2.1 直接升级即可。固定的 .NET SDK 仍为 10.0.405，NuGet 依赖版本保持不变。当前为本地候选。

### 调用方迁移

使用新包重新编译应用。原来按位置调用 `InviteExistingUserAsync(realm, orgId, body, ct)` 的代码要改成下方写法。新参数 `clientId` 对应查询参数 `client_id`，省略时由服务端选择 `account`。自定义客户端需要配置相应的基础 URL。自行实现生成接口的代码也需要补齐新方法。

```csharp
await sdk.OrganizationMember.InviteExistingUserAsync(
    realm, orgId, body, cancellationToken: ct);

var scopes = await sdk.Client.GetAvailableClientScopesAsync(realm, clientUuid, ct);
var providers = await sdk.User.GetFederatedIdentityLinksAsync(
    realm, userId, first: 0, linked: false, max: 20, search: "corp", cancellationToken: ct);
```

管理接口由 520 项增至 522 项。新增的两个查询都使用源生成 JSON 元数据。

| 接口 | 服务端行为和权限 |
| --- | --- |
| `GetAvailableClientScopesAsync` | 使用客户端内部 UUID。返回可供分配的作用域摘要，可能包含已分配项。需要管理该客户端的权限。读取已分配的默认和可选作用域另需查看权限。 |
| `GetFederatedIdentityLinksAsync` | 默认返回已关联身份，需要查看用户的权限。`linked: false` 查询可关联的提供方，需要管理用户及查看身份提供方的权限。结果包含 `providerId`、`displayName` 和 `social` 等字段。原 `GetFederatedIdentityAsync` 仍是独立的服务端接口。 |

### 从 26.8.2 迁移时的检查项

- **权限与配置**　修改 realm 的默认或可选作用域需要 `manage-realm`。向单个客户端分配现有作用域可以使用该客户端的管理权限。FGAP v2 的管理和查看权限独立。升级前检查已有协议映射器和客户端 URI，避免更新或导入时被服务端拒绝。
- **OIDC**　PAR 会拒绝超长参数。默认配置下，256 个字符的 `login_hint` 会得到 HTTP 400 和 `invalid_request`。自定义同意页面要提交服务端渲染的 `session_code`。启用安全重定向 URI 策略时，`localhost` 按主机名规则检查。启用认证等级策略时，确认已有 SSO 会话能满足要求。
- **SCIM**　列表及搜索结果受逐资源查看权限约束。FGAP v1 下 `totalResults` 可能是上界，遇到空页也应按请求的 `count` 推进 `startIndex`。按值列表删除组成员会真正修改成员关系。建议独立核对过去的同步结果，升级不会回溯修复历史数据。
- **SAML**　Keycloak 作为身份代理接收带 `OneTimeUse` 的断言时会检查重复使用和有效期。该约束由服务器执行。

### 验证范围

主包和 Protocols 的原生验收目标为 `linux-musl-x64`。Hosting 与 Platform 仅支持 Managed。FGAP v1 和旧协议配置均运行在 Keycloak 26.8.4 上，不扩展到旧版服务器。Client Types、SSF 和 OID4VC VCI 在隔离环境中单独验证。

## English

All four packages target Keycloak **26.8.4** exclusively. Upgrade directly from SDK 26.8.2.1 and recompile. The .NET SDK remains 10.0.405 and NuGet dependency versions are unchanged. These are local candidates.

The Admin API now exposes 522 operations. The examples above show the updated invitation signature and the two new queries. Use the named `cancellationToken` argument if omitting `clientId`. Update any custom implementations of the generated interfaces. Client scope summaries require client management permission. Reading assigned scopes requires view permission. Federated identity links default to linked identities. Searching available providers requires user management and identity provider visibility.

Review realm-wide scope permissions, stored protocol mappers, redirect URI policies and SSO assurance settings. Submit the rendered consent session code. Handle PAR input errors and SCIM visibility filtering. Reconcile historical group memberships after upgrading SCIM provisioning. SAML brokers enforce one-time assertions on the server.

The core SDK and Protocols use Linux Native AOT on `linux-musl-x64`. Hosting and Platform support Managed execution only. FGAP v1 and legacy protocol profiles use the same 26.8.4 image.

## 参考资料 / References

- [Keycloak 26.8.3](https://github.com/keycloak/keycloak/releases/tag/26.8.3) · [Migration notes](https://github.com/keycloak/keycloak/blob/26.8.3/docs/documentation/upgrading/topics/changes/changes-26_8_3.adoc)
- [Keycloak 26.8.4](https://github.com/keycloak/keycloak/releases/tag/26.8.4) · [Migration notes](https://github.com/keycloak/keycloak/blob/26.8.4/docs/documentation/upgrading/topics/changes/changes-26_8_4.adoc)
- [Baseline](../../../contracts/baseline.json) · [Admin API audit](../../contracts/keycloak-26.8.4-alignment-audit.md) · [Live acceptance](../../contracts/full-live-acceptance.md) · [Platform matrix](../../contracts/platform-capability-matrix.md)
