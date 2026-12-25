# Keycloak.Admin.Sdk v26.8.2.1

## 中文

`26.8.2.1` 是基于 Keycloak **26.8.2** 的 SDK 补丁版本，四个系列包统一为 `26.8.2.1`，目标框架仍为 **.NET 10**。此版本将已审阅的安全依赖更新、协议适配、中央包管理与品牌资源合入 26.8.2 基线；生成的 Admin REST API 仍为 **520 项操作**。

### 相比已发布的 26.8.2

- **安全依赖**：HTTP、ASP.NET Core JWT Bearer/OpenID Connect、COSE、Pkcs、Xml 从 `10.0.15` 更新到 `10.0.16`；COSE 传递解析 CBOR `10.0.16`。Http.Resilience 从 `10.11.0` 更新到 `10.11.1`。Protocols 显式声明 **Microsoft.Bcl.Cryptography 10.0.16** 安全下限。
- **SAML**：ITfoxtec.Identity.Saml2 从 `4.21.1` 更新到 **4.23.1**。适配新版 Artifact GET binding 的原始 QueryString 读取方式，在校验后对 SAMLart/RelayState 分别编码，保留 `+`、`/`、`=`、空格、`&`、`%` 和非 ASCII 数据。覆盖特殊字符、事务重放、重复和冲突 POST 字段回归；现有单值 API 保持不变。
- **IdentityModel**：从 `8.23.0` 升级并统一九个实际加载的组件至 **8.25.0**，包括 JsonWebTokens、Tokens、Protocols/OpenIdConnect、Tokens.Saml、Xml 与 System.IdentityModel.Tokens.Jwt。既有 JWE 兼容实现继续使用平台 RSA/AES-GCM。
- **错误诊断**：保留 26.8.2 的 `KeycloakAdminException.Response`，补齐错误正文捕获、畸形 JSON、媒体类型和安全显示消息等边界回归；保留 64 KiB 正文与两秒读取预算。
- **构建与容器**：仓库 SDK 固定 **10.0.405**；Alpine SDK 使用 `10.0.405-alpine3.24`，ASP.NET 运行时使用 `10.0.16-alpine3.24`。测试 SDK 为 `18.13.0`，coverlet.collector 为 `10.1.1`。协议验收容器采用临时内容根，避免 Windows 挂载目录递归监听。
- **中央包管理**：抽取公共 `Directory.Build.props`，使用 `Directory.Packages.props` 集中显式版本，不启用传递依赖提升，并禁止 VersionOverride。固定仓库包源；独立消费者使用隔离缓存和本地 SDK 包源映射。
- **四包发布元数据**：统一内嵌规范命名的 `keycloak-admin-sdk-icon.png`、中英文 nuspec 更新说明及 `RELEASE-NOTES.txt`；保留用户提供的四幅原始 PNG 字节。旧 26.8.2 四包已有相同图像内容，本版统一文件命名和公共配置。
- **发布门禁**：校验直接/传递漏洞、CriticalBugs 弃用、实际加载的九个 IdentityModel 和加密组件版本，以及四包图标、说明、依赖与版本；最终版本需要新指纹对应的真实服务器和 Linux Native AOT 证据。

### 兼容性与范围

- SDK 包版本为 `26.8.2.1`，目标服务器仍是 **Keycloak 26.8.2**；不更换固定的上游提交、OpenAPI 或服务器镜像 digest。
- 保留 `kc-admin-api` scope/audience 检查及 `ClientCredentialsTokenProviderOptions.Scope`，管理客户端应在签发 realm 配置相应 scope。
- 主包与 Protocols 声明经过验证的 Linux Native AOT 路线；Hosting 和 Platform 继续仅声明 Managed 支持。预览、实验与兼容功能遵循能力目录中的具体边界。
- 当前审计未报告已知漏洞或 CriticalBugs 弃用；传递包 `Microsoft.ApplicationInsights 2.22.0` 的 **Other** 弃用标记仍保留为维护事项，未扩大本次依赖升级范围。
- 四包已由维护者手动上传 **NuGet.org**，官方公开注册信息和搜索索引确认均已列出，并可下载；见[实际发布核验记录](publication.json)。可直接从 NuGet.org 安装，保持所使用模块的版本一致。

### 包与验收

| NuGet 包 | 版本 |
| --- | --- |
| [Keycloak.Admin.Sdk](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.2.1) | 26.8.2.1 |
| [Keycloak.Admin.Sdk.Protocols](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Protocols/26.8.2.1) | 26.8.2.1 |
| [Keycloak.Admin.Sdk.Hosting](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Hosting/26.8.2.1) | 26.8.2.1 |
| [Keycloak.Admin.Sdk.Platform](https://www.nuget.org/packages/Keycloak.Admin.Sdk.Platform/26.8.2.1) | 26.8.2.1 |

**最终 26.8.2.1 候选的全部发布门禁通过（2026-12-10）。 / All final-version release gates passed.**

| 检查 / Validation | 结果 / Result |
| --- | --- |
| Release 编译 / Build | 0 warnings, 0 errors |
| 单测 / Unit tests | 752/752：Core 567、Protocols 96、Hosting 37、Platform 5、Engineering 47；无失败或跳过 / no failures or skips |
| 覆盖率 / Coverage | 全部既有门禁通过；Core 自有源码方法/行/分支 100%，Hosting 与 Platform 方法/行/分支 100% / all policy gates passed |
| 标准协议 / Standard workflows | Managed 434/434；Linux Native AOT 391/391 |
| 兼容协议 / Legacy workflows | Managed 20/20；Linux Native AOT 20/20 |
| Admin FGAP v1 compatibility | Managed / Native AOT 各 492/492；各明确排除 28 项 / 28 explicit exclusions per runtime |
| Admin FGAP v2 stable | Managed / Native AOT 各 478/478；各明确排除 42 项 / 42 explicit exclusions per runtime |
| 验收负向控制 / Gate negative controls | v1、v2 各 14/14 |
| 已支持非稳定功能 / Supported non-stable features | 两种模式各 client-types 2、SSF 19、OID4VCI 7 项 / per-runtime guarded checks |
| 四包独立消费 / Isolated package consumption | Managed 与 linux-musl-x64 Native AOT 通过；实际依赖版本、图标、双语说明、版本及安全审计通过 / passed |
| 来源一致性 / Provenance | 编排、Managed、Native AOT 指纹一致 / matching fingerprints |

- 包构建源码提交 / package build commit: `ba966b096ca5b496bc447fd1a06dd99cf2d3e457`。
- 最终源码指纹 / source fingerprint: `1364c9ff24427d32528458f32ad13f74c840d14f32647952ef0edef261e08517`。
- 协议验证输入指纹 / protocol validation fingerprint: `45563ed0523f07ed4311d964488ed8619644d1f771afbf5db0107c7dd041dca5`。
- [成功候选清单 / Successful candidate manifest](1364c9ff24427d32528458f32ad13f74c840d14f32647952ef0edef261e08517.json)。标签提交另保存最终说明及生成的验收文档，包源码由以上构建提交和指纹追溯。 / The tag also records final documentation and acceptance reports; the package build is traced by the commit and fingerprints above.

GitHub 附件保存原始四包、`release-manifest.json`、`SHA256SUMS.txt` 和验收归档。候选清单的 `published=false` 保留验收时的历史状态，后续手动 NuGet 发布另存 [publication.json](publication.json)。NuGet 签名后的公开包 SHA-256/SHA-512 与 GitHub 原始包哈希分别记录；发布核验逐项比较包内容、图标和双语说明，并验证公开包签名。

[详细升级博客](../../blog/26.8.2.1-upgrade.md) · [中央依赖版本](../../../Directory.Packages.props) · [固定服务端基线](../../../contracts/baseline.json)

## English

`26.8.2.1` is an SDK patch release targeting **Keycloak 26.8.2** and **.NET 10**. All four packages use version `26.8.2.1`. It combines reviewed security updates, protocol adaptations, Central Package Management and shared branding with the 26.8.2 baseline, retaining **520 generated Admin REST operations**.

### Changes from the published 26.8.2 packages

- **Security dependencies:** update HTTP, ASP.NET Core JWT Bearer/OpenID Connect, COSE, Pkcs and Xml from `10.0.15` to **10.0.16**, resolving transitive CBOR at `10.0.16`; update Http.Resilience from `10.11.0` to **10.11.1**. Protocols explicitly publishes the **Microsoft.Bcl.Cryptography 10.0.16** floor.
- **SAML:** update ITfoxtec.Identity.Saml2 from `4.21.1` to **4.23.1**. Adapt Artifact GET binding to the raw QueryString API, encoding validated SAMLart and RelayState individually. Preserve opaque Base64 and special characters; cover transaction replay and ambiguous POST fields while retaining the scalar public API.
- **IdentityModel:** align all **nine runtime components at 8.25.0**, previously `8.23.0`, including JWT, OIDC and SAML dependencies. Retain the existing JWE compatibility implementation with platform RSA/AES-GCM.
- **Error diagnostics:** retain `KeycloakAdminException.Response` and strengthen regressions for bounded response capture, malformed JSON, media types and reviewed display messages. Preserve the 64 KiB/two-second capture limits.
- **Toolchain and containers:** pin **SDK 10.0.405**, Alpine SDK `10.0.405-alpine3.24` and ASP.NET runtime `10.0.16-alpine3.24`; use test SDK `18.13.0` and coverlet.collector `10.1.1`. Isolated protocol hosts use a temporary content root to avoid recursive Windows mount watchers.
- **Build and dependency management:** share Directory.Build.props settings and centralize explicit versions in Directory.Packages.props. Disable transitive pinning and VersionOverride; pin repository sources and verify package consumers with isolated caches and local SDK source mapping.
- **Packaging:** embed the same canonically named icon, bilingual nuspec notes and RELEASE-NOTES.txt in all four packages, preserving all four original brand PNGs byte-for-byte. The old packages already had the same icon image; this release standardizes naming and shared configuration.
- **Release validation:** check vulnerabilities, CriticalBugs deprecations, actual runtime dependency versions, icons, notes and package metadata, and require current-fingerprint live-server and Linux Native AOT evidence.

### Compatibility and availability

The server target, pinned upstream commit, OpenAPI and server image digest remain **Keycloak 26.8.2**. Keep the issuing realm's `kc-admin-api` scope/audience configuration and existing optional Scope settings. Core and Protocols retain verified Linux Native AOT routes; Hosting and Platform declare Managed support only. Consult the capability catalogs for exact supported features.

The current audit reports no known vulnerabilities or CriticalBugs deprecations. The transitive **Microsoft.ApplicationInsights 2.22.0** package retains an **Other** deprecation notice as a follow-up maintenance item.

All four **26.8.2.1** packages have been manually uploaded by the maintainer to **NuGet.org** and independently confirmed as publicly listed, indexed and downloadable. Install the required modules from NuGet.org with matching versions. The [publication record](publication.json) records per-package timestamps, signed-package hashes, signature verification, and payload comparisons with the validated candidate. GitHub retains the original packages and checksums. Historical manifests retain `published=false` from candidate validation; this is a snapshot, not the current NuGet publication status.
