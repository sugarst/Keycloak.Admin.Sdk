# 版本变更

记录可分发版本的变化；本地候选通过验收后生成的机器记录见 [docs/releases](docs/releases/README.md)。实际发布以对应发布记录中的 NuGet 链接和发布时间为准。

## 26.8.4.1（已发布 / Published · 2026-12-29）

- 四个包已在 NuGet.org 上架，仓库签名和包内容核验通过。见[发布说明与下载](docs/releases/26.8.4.1/release-notes.md)、[核验记录](docs/releases/26.8.4.1/publication.json)和 [GitHub Release](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.4.1)。

- 四个包继续面向 Keycloak 26.8.4 和 .NET 10。Protocols 和 Hosting 将 IdentityModel 最低依赖版本提升至 8.26.0。使用中央包管理的应用请同步检查版本固定项。
- All four packages retain Keycloak 26.8.4 and .NET 10. Protocols and Hosting now require IdentityModel 8.26.0 or later. Check any central version pins before upgrading.

## 26.8.4（已发布 / Published · 2026-12-25）

- 维护者已手动发布四个 NuGet 包。四包均可搜索和下载，仓库签名验证通过，包内容与 [GitHub Release v26.8.4](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.4) 附件一致。见[发布记录](docs/releases/26.8.4/publication.json)。
- All four packages are listed, indexed and downloadable on NuGet.org. Repository signatures passed verification. All entries except the NuGet signature match the [GitHub release assets](docs/releases/26.8.4/github-release.json) byte for byte.

- 四包仅面向 Keycloak 26.8.4。Admin API 从 520 增至 522 项。组织邀请新增 `clientId` 参数，需重新编译。详见[升级说明](docs/releases/26.8.4/release-notes.md)。
- Add assignable client scopes and federated identity link queries. Verify delegated permissions, consent form submission, PAR limits and SCIM membership changes on the pinned server. Package dependencies are unchanged.

## 26.8.3.1（已发布 / Published · 2026-12-29）

- 四个包已在 NuGet.org 上架，仓库签名和包内容核验通过。见[发布说明与下载](docs/releases/26.8.3.1/release-notes.md)、[核验记录](docs/releases/26.8.3.1/publication.json)和 [GitHub Release](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.3.1)。

- 四个包继续面向 Keycloak 26.8.3 和 .NET 10。Protocols 和 Hosting 将 IdentityModel 最低依赖版本提升至 8.26.0。使用中央包管理的应用请同步检查版本固定项。
- All four packages retain Keycloak 26.8.3 and .NET 10. Protocols and Hosting now require IdentityModel 8.26.0 or later. Check any central version pins before upgrading.

## 26.8.3（已发布 / Published · 2026-12-25）

- 维护者已手动发布四个 NuGet 包。四包均可搜索和下载，仓库签名验证通过，包内容与 [GitHub Release v26.8.3](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.3) 附件一致。见[发布记录](docs/releases/26.8.3/publication.json)。
- All four packages are listed, indexed and downloadable on NuGet.org. Repository signatures passed verification. All entries except the NuGet signature match the [GitHub release assets](docs/releases/26.8.3/github-release.json) byte for byte.

- 四包精确对齐 Keycloak 26.8.3 的 520 个管理操作。已有用户邀请支持 `clientId`，调用方需重新编译。真实服务回归覆盖作用域管理权限、SCIM 列表与搜索可见性以及 PAR 长度限制。[中英文升级说明](docs/releases/26.8.3/release-notes.md)
- All four packages target Keycloak 26.8.3 exclusively. Recompile callers of `InviteExistingUserAsync` for the new optional `clientId` parameter. Live regressions cover scope assignment, SCIM visibility, invitation targets and PAR limits. Dependency versions are unchanged.

## 26.8.2.1（已发布 / Published）

- 四包已由维护者手动上传 NuGet.org；官方注册信息和搜索索引确认 `26.8.2.1` 均已公开列出并可下载。记录逐包发布时间、签名后 SHA-256/SHA-512、图标和双语说明，以及与验收候选的内容比对；见[NuGet 发布记录](docs/releases/26.8.2.1/publication.json)。 / All four packages were manually uploaded by the maintainer and verified as publicly listed, indexed and downloadable. Record per-package publication times, signed-package hashes, icons, bilingual notes and candidate payload comparisons.
- [GitHub Release v26.8.2.1](https://github.com/sugarst/Keycloak.Admin.Sdk/releases/tag/v26.8.2.1) 保留原始四包、清单、SHA-256 与验收归档；见[首次 GitHub 发布回执](docs/releases/26.8.2.1/github-release.json)。 / GitHub retains the original packages, manifest, checksums and acceptance archive. Historical candidate manifests and the initial GitHub publication receipt retain their original state.

- 四包统一为 `26.8.2.1`，目标仍为 Keycloak `26.8.2` / .NET 10，保留 520 项 Admin 操作及管理 scope 支持。合入安全补丁、SAML 4.23.1 Artifact 适配和 IdentityModel 8.25.0，保留 Bcl.Cryptography 10.0.16 安全下限。
- 公共构建配置与 CPM 中央包管理、SDK 10.0.405 与容器基线、四包统一图标及中英文说明同步纳入发布检查；按最终版本重新生成协议与完整发布验收证据。
- Version all four packages at `26.8.2.1`, retaining Keycloak `26.8.2`, .NET 10, 520 Admin operations and admin scope support. Include security patches, SAML 4.23.1 Artifact adaptation and IdentityModel 8.25.0, with the explicit Bcl.Cryptography 10.0.16 floor.
- Validate shared build settings and Central Package Management, SDK 10.0.405 and container baselines, and consistent embedded icons and bilingual notes. Refresh application protocol and full release acceptance against the final version.

- 最终版本完整门禁通过：752 项单测与覆盖率、四包 Managed/Linux Native AOT 独立消费与安全审计；标准协议 434/391、兼容协议各 20；FGAP v1 两种模式各 492/492、v2 各 478/478，包含各 14 项负向控制及已支持功能复验。 / All final-version gates passed: 752 unit tests, coverage, four-package consumption and audits, standard/legacy protocols, both FGAP routes, negative controls and guarded supported-feature checks.

[详细升级说明 / Detailed upgrade guide](docs/blog/26.8.2.1-upgrade.md) · [中英文发布说明 / Bilingual release notes](docs/releases/26.8.2.1/release-notes.md)

## 26.8.2 本地候选 / Validated local candidate
- 合入 26.8.1.2 的安全依赖修复、SAML 4.23.1 / IdentityModel 8.25.0、CPM、SDK 10.0.405 与品牌资源，保留 Keycloak 26.8.2 目标及管理 scope 支持。下述历史候选验收对应合并前输入；合并后未刷新真实服务器与 Native AOT 验收。
- Merge the 26.8.1.2 security dependency fixes, SAML 4.23.1 / IdentityModel 8.25.0, CPM, SDK 10.0.405 and branding while retaining the Keycloak 26.8.2 target and admin scope support. Historical candidate acceptance below refers to pre-merge inputs; live-server and Native AOT acceptance have not been refreshed for this merge.

- 管理客户端须在签发 realm 分配 `kc-admin-api`。SDK 新增 `ClientCredentialsTokenProviderOptions.Scope` 来请求可选 scope。专项验证了 `401`、`403` 和 `200`。
- 26.8.2 收紧 Protocol Mapper 委派写入和动态客户端注册策略，并按客户端可见性过滤会话统计。官方 OpenAPI 的哈希相同，SDK 继续覆盖 520 项 Admin 操作。
- Managed 与 Linux Native AOT 通过两条 FGAP 路线、应用协议、覆盖率和包消费校验。四个 26.8.2 包处于本地候选状态。
- Assign `kc-admin-api` in the issuing realm. The SDK adds `ClientCredentialsTokenProviderOptions.Scope` for optional scopes. Focused live checks verified `401`, `403`, and `200`.
- Keycloak tightens delegated protocol mapper writes and dynamic registration policies and filters session statistics by client visibility. The pinned OpenAPI hash is identical, and the SDK covers 520 Admin operations.
- Managed and Linux Native AOT passed both FGAP routes, application protocols, coverage, and package consumption. All four 26.8.2 packages are local candidates.

[中英文完整升级说明 / Complete bilingual upgrade notes](docs/releases/26.8.2/release-notes.md)

## 26.8.1.2（开发中 / Unreleased）

- 原样保存用户提供的四幅品牌 PNG，四包统一使用纯图形版 `keycloak-admin-sdk-icon.png`；本轮按要求仅重打包并核对包内容、依赖及程序集哈希，未重新运行测试。
- Preserve all four supplied brand PNGs byte-for-byte and use the symbol-only `keycloak-admin-sdk-icon.png` in every package. Repack only as requested, checking package contents, dependencies and assembly hashes without rerunning tests.
- 四包统一内嵌项目品牌 PNG 图标与本版中英文更新说明，同时提供包内 `RELEASE-NOTES.txt`。发布检查核对图标字节、尺寸、说明版本及四包一致性；图标和说明纳入验收指纹，重新生成候选及 SHA-256，依赖版本保持不变。
- Embed one shared project PNG icon and bilingual release notes in all four packages, including `RELEASE-NOTES.txt`. Validate icon bytes/dimensions and versioned notes, fingerprint the publishing assets, and regenerate the candidate and SHA-256 hashes without changing dependency versions.
- 将四个发布包的共同元数据抽取至 `src/Directory.Build.props`，所有显式包版本集中到 `Directory.Packages.props`，依赖版本与发布清单保持不变。固定仓库包源，为独立消费配置本地 SDK 包源映射；将中央版本和 NuGet 配置纳入验收指纹，并同步容器与 CI 缓存输入。
- Extract shared publishing metadata into `src/Directory.Build.props` and centralize explicit package versions in `Directory.Packages.props`, preserving dependency versions and package manifests. Pin repository package sources, map SDK consumer references to the local feed, fingerprint central versions and NuGet configuration, and update container and CI cache inputs.
- CPM 改造后的完整 Release 候选门禁通过：752 项单测及覆盖率、四包 Managed/Linux Native AOT 消费与安全审计；FGAP v1 两种模式各 492/492、v2 各 478/478，包含负向控制和已支持非稳定功能复验。候选清单保存四包 SHA-256 和来源指纹，尚未上传 NuGet。
- Pass the full Release candidate gates after the CPM refactor: 752 unit tests and coverage, four-package Managed/Linux Native AOT consumption and security audits; 492/492 FGAP v1 and 478/478 v2 checks in each runtime, including negative controls and guarded checks for supported non-stable features. The unpublished candidate manifest records all four package hashes and source fingerprints.
- COSE 与传递 CBOR 更新至 10.0.16，Protocols 显式声明 Bcl.Cryptography 10.0.16 安全下限，修复 CVE-2026-128145 与 CVE-2026-133286。HTTP、ASP.NET Core 认证与 Pkcs/Xml 同步至 10.0.16，Http.Resilience 更新至 10.11.1；IdentityModel 依赖族统一至 8.25.0，ITfoxtec SAML 更新至 4.23.1。
- 固定 SDK 10.0.405、Alpine SDK 10.0.405 和 ASP.NET 运行时 10.0.16，更新测试 SDK 与覆盖率收集器。验证流程检查发布依赖版本、直接/传递漏洞，以及独立 NuGet 消费者实际加载的加密组件版本。
- SAML Artifact 保持现有单值 API，在回调和状态验证后对参数逐一编码，使用新版 GET Binding 要求的 QueryString。新增特殊 Base64/RelayState、重复与冲突 POST 字段回归；Hosting 门禁最低 37 项测试。安全审计增加 CriticalBugs 弃用检测，独立包消费要求九个 IdentityModel 组件均为 8.25.0。
- 补齐错误正文捕获流、错误消息白名单与异常 JSON 的安全回归，简化媒体类型解析后的冗余判断。隔离协议测试使用容器临时内容目录，避免 Windows 挂载目录上的递归文件监听。
- 本次补丁验证通过：752 项单测及既有覆盖率门禁、四包打包与独立消费、直接/传递依赖漏洞和严重缺陷弃用审计、Linux Native AOT 包消费。标准协议托管 434/434、原生 391/391；兼容协议两种模式各 20/20，新输入证据已归档。
- Update COSE and transitive CBOR to 10.0.16, and publish an explicit Bcl.Cryptography 10.0.16 security floor from Protocols to fix CVE-2026-128145 and CVE-2026-133286. Update HTTP, ASP.NET Core authentication and Pkcs/Xml to 10.0.16, and Http.Resilience to 10.11.1; align the IdentityModel family at 8.25.0 and update ITfoxtec SAML to 4.23.1.
- Pin SDK 10.0.405 and the Alpine SDK/runtime images to 10.0.405/10.0.16. Update test tooling, verify published dependency versions, audit direct/transitive vulnerabilities, and check the cryptography versions loaded by an independent NuGet consumer.
- Preserve the scalar Artifact API, encode each validated value into the GET binding's QueryString, and cover opaque Base64/RelayState and ambiguous POST fields. Require at least 37 Hosting tests, reject CriticalBugs deprecations, and verify all nine IdentityModel runtime components at 8.25.0 in the independent package consumer.
- Cover bounded error-body streams, reviewed display messages and malformed JSON, and remove a redundant post-parse media-type check. Use a temporary content root for isolated protocol hosts to avoid recursive file watchers over Windows mounts.
- Validate this patch with all 752 unit tests and existing coverage gates, four-package packing and consumption, direct/transitive vulnerability and critical-bug deprecation audits, and Linux Native AOT package consumption. Standard protocols pass 434/434 Managed and 391/391 native checks; legacy protocols pass 20/20 in each mode, with current-input evidence archived.

## 26.8.1（本地候选通过验收 / Validated local candidate）

- 更新 COSE、HTTP、ASP.NET Core 认证与加密依赖。通过 COSE 传递解析 `System.Formats.Cbor` 10.0.15，修复 `CVE-2026-118747`。同步更新 SAML 和测试依赖。
- 验证流程在检查应用能力矩阵前准备固定的 Keycloak 源码。Kerberos 测试容器使用完整服务主体 `HTTP/localhost@SDK.TEST` 获取票据，避免 CI 的 DNS 搜索域改变主体名称。就绪检查要求成功获取真实服务票据。
- Update COSE, HTTP, ASP.NET Core authentication, and cryptography dependencies. Resolve `System.Formats.Cbor` 10.0.15 through COSE to address `CVE-2026-118747`. Update the SAML and test dependencies.
- Prepare pinned Keycloak sources before validating the application capability matrix. Request tickets for the exact principal `HTTP/localhost@SDK.TEST` so CI DNS search domains cannot alter it. The readiness probe requires a real service ticket.
- 正式版本号的四包候选已通过全部本地发布门禁。740 项测试全部通过，标准协议托管 434/434、Linux Native AOT 391/391，兼容协议两种模式各 20/20。Admin FGAP v2 两种模式各 478/478，FGAP v1 各 492/492。见[候选清单与包哈希](docs/releases/26.8.1/00a525ca47d4cb14cd4bab44c39618cc88c437b921e1a5459050c393a6743d9c.json)。
- The four packages with the stable version passed all local release gates. All 740 tests passed. Standard protocols passed 434/434 Managed and 391/391 Linux Native AOT checks, and legacy protocols passed 20/20 in each mode. Admin FGAP v2 passed 478/478 and FGAP v1 passed 492/492 in each mode. See the [candidate manifest and package hashes](docs/releases/26.8.1/00a525ca47d4cb14cd4bab44c39618cc88c437b921e1a5459050c393a6743d9c.json).

## 26.8.1-preview.3（已发布至 NuGet / Published on NuGet）

维护者已手动发布四个包，公开版本已由 NuGet 官方元数据确认；详见[中英文发布说明 / Bilingual release notes](docs/releases/26.8.1-preview.3/release-notes.md)。

- **Hosting 测试补齐 / Coverage**：35 项 Hosting 测试使自有源码方法、行、分支覆盖率达到 100%，三项门槛均固定为 100%。将 SAML 签名后的安全校验抽成内部方法，复用已绑定 ID Token 的 claims 完成认证强度检查；补齐注销、MCP、Options 重建、异步策略及签名绑定/拒绝测试。
- Reach 100% Hosting source method, line and branch coverage with 35 tests and mandatory 100% gates. Independently verify post-signature SAML checks, reuse the bound ID-token claims for assurance, and exercise logout, MCP, options reload, asynchronous host policy and signed binding failure cases.

- **工程整理 / Engineering**：保留四个发布包，解决方案按 Unit、Integration、PackageConsumption 分组；Platform 与工程工具测试独立，核心测试解除对集成验收程序的引用。共享 AOT 断言和工具基础设施分别集中到 `tests/Shared`、`tools/Shared`，统一测试依赖版本，增加 Platform/Hosting 独立覆盖率门禁及双扩展包消费检查。
- Keep four shipping packages; separate unit, integration and package-consumption projects. Isolate Platform and engineering tests, share AOT-safe assertions and tool infrastructure explicitly, centralize test dependencies, and add independent Platform/Hosting coverage gates with Managed package-consumption checks.

- 当前源码全量复验通过：标准协议 Managed 434/434、Native AOT 391/391，兼容协议各 20/20；Admin v2 各 478/478、v1 各 492/492；728 项测试、两路线各 14 项门禁负向控制、六套非 Stable 受保护复验及严格原生包消费全部通过。完整 `Release.cs --bootstrap` 生成通过验收的本地候选，四包随后由维护者手动发布至 NuGet。
- Revalidate current inputs: standard protocols 434/434 Managed and 391/391 Native AOT, legacy 20/20 per runtime; Admin v2 478/478 and v1 492/492 per runtime. Pass 728 tests, 14 negative controls per route, six guarded non-Stable runs and strict native package consumption. Full `Release.cs --bootstrap` produces the validated local candidate; the maintainer manually published all four packages to NuGet.

- 真实验收补强：托管全量流程新增微软引擎创建/删除、配置刷新、协议关闭及官方本地遥测通道检查；发布门禁强制核对对应证据，并增加错误运行模式证据的负向控制。修复 AOT Docker 构建上下文遗漏解决方案根标记，导致协议开关生成器无法定位仓库的问题。
- Strengthen live acceptance with Microsoft-engine create/delete, configuration reload, protocol shutdown and official local-channel telemetry checks. Require matching business evidence and reject wrong-runtime claims. Fix the missing solution root marker in the AOT Docker context, which prevented the protocol flag generator from locating the repository.

- Platform 同包改用 Microsoft.FeatureManagement 4.8.0 及官方 Application Insights 评估遥测适配器，移除自写 HTTP/JSON 发送器；遥测需 publisher 和逐开关显式启用。Platform 不再声明 Native AOT 支持；主包/Protocols 原生验证使用核心快照门禁，不引用 Platform。补充官方 publisher 内存通道测试、完整配置和文档。本次源码与证据语义变更后须重跑真实业务验收。
- Use Microsoft.FeatureManagement 4.8.0 and its official Application Insights publisher inside Platform, removing the custom HTTP/JSON sender. Require publisher and per-flag telemetry opt-ins. Platform is Managed-only; core/Protocols native tests use the core snapshot gate without Platform. Add official-publisher tests, full configuration and docs. Live business evidence must be regenerated for changed inputs and evidence semantics.

- **架构变更（preview.3，破坏性）**：移除独立的 `Keycloak.Admin.Sdk.FeatureManagement` 包，在 Managed `Keycloak.Admin.Sdk.Platform` 内统一快照及微软引擎入口，控制 Admin 与协议能力；开关目录共 66 项。验收证据使用 `platformGate` / `platformGateBusinessGuards`，Platform 覆盖率在独立测试工程统计。已发布 preview.2 的范围不变。
- 建立独立于 Admin API 的全能力矩阵：固定源码的 80 个功能开关及 52 个独立应用协议／宿主集成能力族，明确服务端责任边界；52/52 完成实现与晋升，完整覆盖门禁通过。
- 新增 Protocols 模块：OIDC、标准/委托/旧版/JWT 授权、Device/CIBA、PAR、JAR/JARM、兼容响应、认证强度、资源指示器、参数化 scope、客户端断言、SCIM、账户、注册、UMA、AuthZen、Client Admin v2、OpenAPI、Docker、DPoP、身份代理与 SSF。
- 补齐钱包 JWT VC、SD-JWT、mdoc、加密签发、Offer/二维码、预授权、刷新/撤销、OID4VP 和客户端 attestation；增加 WebAuthn、Passkey、Kerberos、恢复码、邮箱确认、临时用户和独立控制的弃用兼容入口。
- 新增 Managed Hosting 模块：ASP.NET Core OIDC/资源令牌、服务端票据、前/后通道注销、MCP 资源元数据和 SAML SP 签名/加密/单点注销。Managed 专属证据不能晋升 Native AOT。
- 协议源码行和分支覆盖率要求 100%，真实流程验证用户同意、独立验签、持久化结果、拒绝、撤销、过期和重放。能力按固定版本、输入指纹、运行模式/RID 独立晋升，由 `Keycloak.Admin.Sdk.Platform` 的统一开关面最后开放或关闭。
- 标准应用验收 Managed 434/434、Native AOT 391/391；旧版兼容计划各 20/20。Client Types、SSF、OID4VC 的 28 个 Admin 操作完成 v2 托管及原生独立晋升与受保护复验；14 个 FGAP v1 专用操作继续保留兼容阶段，默认稳定路线不扩大。
- 测试共 728 项：核心 567、协议 96、宿主 35、平台 5、工程与证据 25；协议源码行／分支覆盖均为 100%。补充未晋升目录的关闭状态测试，并按服务端异步提交语义等待工作流持久化，避免重复发送写操作。
- 所有 Preview、Experimental 和 Deprecated 能力仍须明确选择，并通过对应服务器功能及最终宿主开关；晋升不修改上游阶段。preview.3 已发布至 NuGet，已发布 preview.2 的功能范围不变。
- **Architecture (preview.3, breaking)**: Replace the separate `Keycloak.Admin.Sdk.FeatureManagement` package with Managed `Keycloak.Admin.Sdk.Platform`, offering snapshot and Microsoft-engine entry points across the same 66-flag Admin/protocol switch surface. Acceptance evidence uses `platformGate*`; Platform coverage has an independent test project. Published preview.2 scope is unchanged.
- Add separate matrices for 80 pinned upstream features and 52 application capability families. All 52 reviewed families are implemented and independently promoted; the complete-coverage gate passes within the documented server/host responsibilities and verified runtimes.
- Add Protocols and Managed Hosting, including secure OIDC/OAuth, delegation, SAML, authorization, account, provisioning, wallets, WebAuthn/Passkeys, Kerberos, transient users and explicitly controlled legacy compatibility. Standard workflows pass 434 Managed / 391 Native AOT checks, with 20 legacy checks per runtime. Independently promote and guard all 28 optional Admin operations for v2 Managed / Native AOT; retain 14 FGAP v1 compatibility operations.
- Preserve explicit per-capability non-Stable opt-ins and current-input/runtime evidence. The `Keycloak.Admin.Sdk.Platform` switch surface controls final exposure. preview.3 is published on NuGet; published preview.2 capabilities are unchanged.
- Pass 728 tests: 567 core, 96 protocol, 35 hosting, 5 platform and 25 engineering tests, with 100% protocol source line/branch coverage. Verify unpromoted catalog entries remain closed, and await asynchronous workflow persistence without replaying writes.

## 26.8.1-preview.2（已发布至 NuGet）

**中文：相较 26.8.1-preview.1**

目标仍为精确的 Keycloak 26.8.1，生成接口仍为 520 个；默认正式路线和兼容路线的验收范围保持不变。

- 补全集成验收、协议夹具、并发等待和工具进程中的 CancellationToken 传递，增加取消及独立清理验证。
- 能力目录与支持配置增加 schema 2，按接口、FGAP 路线、运行模式及 Native AOT RID 记录验证；旧配置继续要求托管与原生证据。
- 主包提供统一宿主开关及可原子刷新的 AOT 配置快照，FeatureManagement 托管适配器复用同一门禁。
- 增加隔离功能验证、逐项晋升和最终受策略保护复验；构建指纹防止用旧程序验证新源码，发布流程检查所有已支持非 Stable 组合。FeatureManagement 负责最后的灰度开放和关闭，验证及晋升工具不修改宿主开关。
- Client Types 两个操作完成托管 v2 的独立验证与晋升，仍保留 Experimental 阶段并默认关闭；AOT 和 v1 组合不继承该支持状态。
- 两个包的发布说明采用 Markdown 并提供可编译的使用示例；FeatureManagement 包补充包内 README。
- 测试从 preview.1 对应源码的 567 项增加至 586 项。本版本已通过全部测试、覆盖率门禁、严格 Native AOT、两条 FGAP 路线各自的托管/原生业务验收及 Client Types 受保护复验；v2 各 478/478，v1 各 492/492。
- SSF 和 OID4VC VCI 尚未晋升支持；非 Stable 功能不会自动开启。两个包已发布至 NuGet：[主包](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.1-preview.2)、[FeatureManagement 扩展](https://www.nuget.org/packages/Keycloak.Admin.Sdk.FeatureManagement/26.8.1-preview.2)。

**English: changes since 26.8.1-preview.1**

The exact Keycloak target remains 26.8.1, with 520 generated operations. The default stable and compatibility acceptance scopes are unchanged.

- Propagate CancellationToken through integration acceptance, protocol fixtures, concurrent waits and tool processes; add cancellation and independent cleanup checks.
- Add schema 2 capability catalogs and support configuration, recording verification by operation, FGAP route, runtime and Native AOT RID. Existing configurations retain their requirement for both managed and native evidence.
- Add a shared host feature gate and an atomically replaceable Native AOT flag snapshot. The managed FeatureManagement adapter uses the same gate.
- Introduce isolated candidate validation, scoped support promotion and final guarded acceptance. Build fingerprints prevent stale executables from validating changed inputs, and release gates check every supported non-stable combination. FeatureManagement controls the final rollout and shutdown; validation and promotion tools leave host flags unchanged.
- Verify and promote both Client Types operations for Managed / FGAP v2 only. They remain Experimental and disabled by default; Native AOT and FGAP v1 do not inherit this support.
- Provide Markdown package release notes with compilable examples for both packages, and include a README in the FeatureManagement package.
- Increase tests from 567 on the preview.1 source to 586. All tests, coverage gates, strict Native AOT, both routes in managed/native modes and guarded Client Types acceptance pass: 478/478 per v2 run and 492/492 per v1 run.
- SSF and OID4VC VCI remain unpromoted. Non-stable features are not enabled automatically. Both preview.2 packages have been published to NuGet: [core](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.1-preview.2) and [FeatureManagement](https://www.nuget.org/packages/Keycloak.Admin.Sdk.FeatureManagement/26.8.1-preview.2).

本地验收候选、源码指纹及候选包 SHA256 / Local acceptance candidate, source fingerprint and candidate package SHA256: [候选记录 / candidate record](docs/releases/26.8.1-preview.2/83bb57fe71297c43802b47e945f9efb8acc594d50c226f6ef4c531ecc7d0d402.json)。实际发布状态与公开包信息 / Publication status and public package information: [发布记录 / publication record](docs/releases/26.8.1-preview.2/publication.json)。

## 26.8.1-preview.1（已在 NuGet 提供）

- SDK 包版本改为对齐 Keycloak 26.8.1；预览阶段使用 `preview.N` 递增。当前产出主包和 FeatureManagement 两个 NuGet 包。
- 修复升级隔离构建时缺少嵌入能力目录的问题，新目标仍从未验收状态开始。
- 工具编译检查使用隔离输出目录，避免 Windows 发布流程覆盖正在运行的程序。
- 发布流程将来源、包 SHA-256 和验收摘要同步保存到 Git 跟踪的目录，区分 SDK 提交与 Keycloak 上游提交。

NuGet 已提供 [主包](https://www.nuget.org/packages/Keycloak.Admin.Sdk/26.8.1-preview.1) 和 [FeatureManagement 包](https://www.nuget.org/packages/Keycloak.Admin.Sdk.FeatureManagement/26.8.1-preview.1)。已下载包的来源 commit 均为 `0d1213b`；历史本地候选与公开包的 SHA256 不同，不能将其视作同一制品。能力范围、兼容路线和排除项见 [README](README.md#keycloak-2681-能力边界)；历史验收仅代表其对应源码。
