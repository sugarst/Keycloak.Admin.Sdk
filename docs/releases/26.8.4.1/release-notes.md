# Keycloak Admin SDK 26.8.4.1

[GitHub Release v26.8.4.1](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.4.1) · [NuGet.org](publication.json) · [GitHub assets](github-release.json) · [Validation manifest](c3ae6d61c5ffc2083a2120ae2a92347fc567d90a61794cdc3e30c9965465c155.json)

## 下载 / Downloads

| NuGet.org | 发布时间 / Published (UTC) |
| --- | --- |
| [Keycloak.Admin.Sdk](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.4.1) | 2026-12-29T07:28:10.237Z |
| [Keycloak.Admin.Sdk.Protocols](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Protocols/26.8.4.1) | 2026-12-29T07:28:30.807Z |
| [Keycloak.Admin.Sdk.Hosting](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Hosting/26.8.4.1) | 2026-12-29T07:28:46.333Z |
| [Keycloak.Admin.Sdk.Platform](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Platform/26.8.4.1) | 2026-12-29T07:28:59.917Z |

## 中文

本维护版本仅面向 Keycloak 26.8.4，保留 .NET 10 基线和 SDK 公共 API。请将所用的 SDK 包统一升级至 26.8.4.1。从更早的服务端版本迁移时，请参阅 [Keycloak 26.8.4 升级说明](../26.8.4/release-notes.md)。

Protocols 和 Hosting 将以下依赖的最低版本从 8.25.0 提升至 8.26.0。使用中央包管理时，请检查应用中固定的版本。

- Microsoft.IdentityModel.JsonWebTokens
- Microsoft.IdentityModel.Protocols.OpenIdConnect
- Microsoft.IdentityModel.Tokens.Saml

Managed 和 Linux Native AOT 各通过 FGAP v2 稳定路线 480 项及 v1 兼容路线 494 项。Hosting 和 Platform 仅支持 Managed。

维护者手动上传的四个包均已收录，可搜索和下载。NuGet.org 仓库签名和目录 SHA-512 校验通过。除新增的 `.signature.p7s` 外，包内文件与 GitHub 附件逐项一致。原始验收清单保留构建时的候选状态。

## English

This maintenance release targets Keycloak 26.8.4 exclusively and retains .NET 10 and the public SDK API. Use version 26.8.4.1 for all SDK packages in your application. For server upgrades, see the [Keycloak 26.8.4 migration notes](../26.8.4/release-notes.md).

Protocols and Hosting raise the minimum version of the three IdentityModel dependencies listed above from 8.25.0 to 8.26.0. Review any central package pins. Managed and Linux Native AOT each passed 480 FGAP v2 checks and 494 v1 compatibility checks. Hosting and Platform support Managed only.

All four packages are listed, indexed and downloadable. Repository signatures and catalog SHA-512 hashes passed verification. Every file except the added `.signature.p7s` matches the corresponding GitHub asset. The original manifest records the candidate state at build time.
