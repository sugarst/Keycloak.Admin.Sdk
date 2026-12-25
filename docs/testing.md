# 测试与验证

从仓库根目录运行；.NET SDK 版本以 [global.json](../global.json) 为准。文件式工具支持 `--help`；全部工具入口、参数和文件影响见 [tools 工具总览](tools-overview.md)。YAML 使用 `.yaml`；升级与发布验收见 [单基线流程](single-target-workflow.md)。

修改文件式工具或其共享源码后，可用 `dotnet run --no-cache --file tools/Verify.cs` 强制重新构建，确保执行当前源码的验证规则。

## 常用入口

| 目的 | 命令 |
| --- | --- |
| 构建、单测、覆盖率、打包 | `dotnet run --file tools/Verify.cs -- --skip-native-publish` |
| 同时验证当前平台 Native AOT | `dotnet run --file tools/Verify.cs` |
| 同时验证 Linux 容器 Native AOT | `dotnet run --file tools/Verify.cs -- --native-container` |
| 仅运行 MSTest | `dotnet test tests/Keycloak.Admin.Sdk.Tests -c Release` |
| 隔离 Keycloak 场景 | `dotnet run --file tools/Test-Integration.cs`；原生加 `-- --native-aot` |
| 26.8.3 升级专项回归（含 FGAP 作用域、SCIM 可见性） | `dotnet run --file tools/Test-Integration.cs -- --upgrade-regressions` |
| 26.8.3 升级专项回归（Linux Native AOT） | `dotnet run --file tools/Test-Integration.cs -- --upgrade-regressions --native-aot` |
| 两条路线、托管/AOT 全量验收及证据更新 | `dotnet run --file tools/Test-AllAdminRoutes.cs -- --update-docs` |
| 独立源码审计 | `dotnet run --file tools/Audit-Contracts.cs`；在线来源核验加 `-- --online` |
| 隔离非 Stable 功能验证 | `dotnet run --file tools/Test-Feature.cs -- --feature=client-types`；原生加 `--native-aot`，晋升后加 `--guarded` |
| 按操作、路线和环境晋升 | `dotnet run --file tools/Check-FeatureAcceptance.cs -- --evidence=<candidate.json> --promote` |
| 所有已支持非 Stable 组合复验 | `dotnet run --file tools/Test-SupportedFeatures.cs`；发布流程会自动执行 |

Windows 原生发布需要 Visual Studio C++ 桌面工具链和 Windows SDK；Linux 需要 clang、zlib 开发库，或使用上述 Docker 入口。跳过原生发布仅适用于常规开发检查。

非 Stable 功能按“候选验证 → 审阅晋升 → 受策略保护复验 → 宿主灰度”推进，职责、命令与失败处理见 [完整流程](non-stable-feature-lifecycle.md)。

## 测试工程分组

解决方案按 `tests/Unit`、`tests/Integration`、`tests/PackageConsumption` 分组。四个单元测试工程各自对应一个发布包；Platform 的微软开关与可选遥测断言独立执行。`Engineering.Tests` 验证验收证据、取消和子进程，不再让核心单测依赖 IntegrationTests。

核心托管测试和 AotSmoke 通过 `tests/Shared/CoreContracts.props` 显式共享 AOT 安全断言；不使用通配符引入 Managed 测试。两个包消费工程均纳入解决方案：AotSmoke 验证主包/Protocols 的原生包，Managed PackageSmoke 验证 Hosting/Platform 的实际 NuGet 图和默认关闭遥测。没有增加发布包。

## 契约测试与覆盖率

每个生成操作有一个独立 MSTest 入口，映射见 [测试矩阵](contracts/admin-api-test-matrix.md)。期望值冻结在 [admin-api-test-matrix.json](../contracts/admin-api-test-matrix.json)，来自独立 Java token 扫描和发布定义。查询参数逐一隔离测试，以检出同类型参数互换；模型同时检查嵌套往返与单字段 wire 映射，避免对称读写错误相互抵消。媒体类型、动态分派等另有 [手写专项断言](../tests/Shared/Contracts/AlignmentContracts.cs)。

操作矩阵通过 `IKeycloakAdminClient` 及生成资源接口调用。托管测试核对接口与实现的签名、参数名及默认值，并用 Moq 验证资源替换；DI 别名和六个原始入口的接口调用同时进入 Native AOT 验证。支持策略及平台开关面工厂另验证返回值可通过接口使用。

`Verify.cs` 检查生成一致性和门禁负向控制，再运行 MSTest，将本次目录写入 `artifacts/test-results/latest.txt`。覆盖率门禁只读取该次 TRX 引用的 Cobertura；操作缺失、重复、跳过、失败或低于 [coverage-policy.json](../tests/coverage-policy.json) 均返回非零。当前测试总数、实测指标及统计口径仅在 [覆盖率报告](contracts/test-coverage.md) 维护。

Platform 与 Hosting 分别由 `Check-ModuleCoverage.cs` 读取独立 TRX/Cobertura，报告见 [Platform](contracts/platform-coverage.md)、[Hosting](contracts/hosting-coverage.md)。Platform 与 Hosting 均要求源码方法、行、分支覆盖率 100%；Hosting 的 37 项测试包含框架事件与 Options 重建、签名 SAML 完整绑定、独立签名后校验、HTTP/XML 边界、证书清理及乱序注销存储。策略见 [module-coverage-policy.json](../tests/module-coverage-policy.json)。

需要单独收集覆盖率时：

```shell
dotnet test tests/Keycloak.Admin.Sdk.Tests -c Release --logger 'trx;LogFileName=contracts.trx' --results-directory artifacts/test-results/manual-run --collect 'XPlat Code Coverage'
dotnet run --file tools/Check-Coverage.cs -- --results=artifacts/test-results/manual-run
```

每次使用新的结果目录。`Generate-TestMatrix.cs -- --check` 核对冻结矩阵与强类型入口；审阅来源后可用 `-- --refresh-contracts` 更新。`Check-Coverage.cs -- --self-test` 验证门禁拒绝条件。

## 依赖边界

常规测试的直接包引用均设为 `PrivateAssets="all"`，项目不可打包；MSTest 和 Coverlet 版本统一定义在 [测试构建配置](../tests/Directory.Build.props)。

| 包 | 用途 |
| --- | --- |
| Microsoft.NET.Test.Sdk、MSTest.TestAdapter、MSTest.TestFramework | 测试发现、运行及断言 |
| coverlet.collector | Cobertura 覆盖率 |
| AutoFixture、Bogus | 请求样本、局部固定种子的用户数据 |
| Moq、PasswordGenerator | token/策略交互次数、密码透传与错误脱敏 |

`ManagedTestDataTests.cs` 中的测试数据工具只进入 MSTest 项目，不进入 AOT。关键字段、密码策略边界仍用明确样本；随机测试不依赖特定输出。核心包不引用测试依赖，`Verify.cs` 检查四个 nuspec 的直接依赖清单、安全补丁版本及包数量，并对解决方案和独立包消费项目执行包含传递依赖的 NuGet 漏洞审计和 CriticalBugs 弃用审计。

构建配置分层维护：根 `Directory.Build.props` 保存共同工具链与编译规则，`src/Directory.Build.props` 保存四个发布包共用的许可证及 README 元数据，`tests/Directory.Build.props` 保存测试依赖和非打包规则。所有显式 NuGet 版本统一在根 `Directory.Packages.props`，项目只声明使用哪些包；不启用传递依赖提升，也不允许项目通过 VersionOverride 绕过中央版本。此次 CPM 抽取保持原有依赖版本及发布依赖清单不变。

根 `NuGet.Config` 只使用 nuget.org，隔离个人机器上的其他源。独立包消费通过 `SdkPackageFeed` 环境变量选择当前本地产物目录，并使用 `tests/PackageSmoke.NuGet.Config`：SDK 自身的精确版本只映射至 `sdk-local`，外部依赖映射至 nuget.org。`Verify.cs` 与 Docker 流程自动设置该变量并使用新的隔离缓存。中央版本文件及两份 NuGet 配置均纳入证据指纹，修改它们后必须重新验收。

四包的 `PackageIcon` 和 `PackageReleaseNotes` 由 `src/Directory.Build.props` 统一配置。`src/Branding/icons/` 原样保存四幅项目品牌 PNG，四包统一使用纯图形版 `keycloak-admin-sdk-icon.png`，`src/Branding/RELEASE-NOTES.txt` 保存本版中英文说明；每个包根目录都包含选定 PNG 与说明文本，nuspec 的 `releaseNotes` 与该文本一致。`Verify.cs` 检查实际 nupkg 的图标路径、原始 PNG 尺寸/大小/字节及中英文说明和包版本。上述资源纳入验收指纹，PNG 按原始字节计算；完整发布候选通过 `Release.cs` 重建四包清单及 SHA-256。仅修改图标时可按维护者明确要求使用 `dotnet pack --no-build --no-restore` 保留既有程序集重打包，另行记录二进制来源、包哈希及未重跑测试的事实。

`Verify.cs` 在本开发分支将主包、Platform、Protocols 和 Hosting 四个包写入 `artifacts/packages/<packageVersion>/`。主包直接依赖 Microsoft.Extensions.Http 10.0.16 和 Microsoft.Extensions.Http.Resilience 10.11.1；Platform 直接依赖 Protocols、Microsoft.FeatureManagement 4.8.0 和官方 Application Insights 遥测适配器，主包为传递依赖，Platform 仅声明 Managed 支持；Protocols 依赖主包、IdentityModel、COSE 和显式 Bcl.Cryptography 10.0.16 安全版本下限，CBOR 10.0.16 由 COSE 传递引入；Hosting 依赖 Protocols、ASP.NET Core OIDC/JWT、ITfoxtec SAML、Pkcs 和 Xml，要求 ASP.NET Core 10.0.16 或更高的 10.0 补丁版本，仅声明 Managed 支持。Hosting 使用 ITfoxtec 4.23.1，显式约束 Protocols.OpenIdConnect 和 Tokens.Saml 至 8.25.0，使九个 IdentityModel 组件统一为 8.25.0；包消费检查实际加载的全部九个组件版本。Hosting 保留 Pkcs/Xml 10.0.16 的显式 NuGet 依赖，并用未声明直接 ASP.NET Core FrameworkReference 的独立消费项目验证实际加载的 Pkcs、Xml、COSE、CBOR 和 Bcl 均不低于 10.0.16。独立的版本目录避免混入其他版本产物。

`ResilienceContracts.cs` 的七组测试验证默认关闭、408/429/5xx/连接故障重试及响应释放、写入/内容/Token POST 排除、401 组合次数与策略单次判断、单次/总超时、Retry-After、取消、命名读熔断及流交付边界；校验所有配置限制。该文件同时链接到 AotSmoke，原生程序从本次 NuGet 包还原并实际启用管道，覆盖序列化关闭反射及裁剪边界。

## 原生与真实业务验收

`Verify.cs` 的原生步骤通过 `SdkPackageFeed` 让 `AotSmoke` 引用本次本地 NuGet 主包与 Protocols 包（不引用 Managed Platform），源码链接执行完整管理操作矩阵、模型、适用的运行时、DI、能力策略及协议传输断言。直接构建 `AotSmoke` 项目时默认使用项目引用。托管通过后仍需实际发布并运行原生程序。Managed 快照验收记录 `snapshot-v1`，Native AOT 使用核心快照夹具并记录 `core-snapshot-v1`；官方微软引擎与遥测只在 Managed 单测中验证，详见 [平台开关面](platform-feature-gate.md)。

隔离协议验收容器将 ASP.NET Core 内容目录设为 `/tmp`，避免宿主配置文件监听器递归扫描 Windows 挂载的源码和构建目录；工作目录、源码指纹和证据路径仍使用 `/workspace`。

应用协议使用独立的 `Keycloak.Admin.Sdk.Protocols.Tests` 测试集和 `Check-ProtocolCoverage.cs` 门禁，要求其源码行和分支覆盖率 100%。`Test-ApplicationProtocols.cs` 对固定版本的临时 Keycloak 实例运行选定真实工作流，原生加 `--native-aot`；这些结果不等于完整协议晋升。全能力覆盖情况见 [矩阵](contracts/platform-capability-matrix.md) 和 [实施说明](full-platform-coverage.md)。

`Test-Integration.cs` 使用固定 digest、临时本机端口和隔离 realm，退出时清理容器。原生模式自动构建 Linux 程序；已有二进制可加 `--no-build-native`。需要持久化 PostgreSQL 时使用 [本地服务](../local/keycloak/README.md) 的 `test` / `test-native`，全量业务验收使用 `test-full` / `test-full-native`。

`--upgrade-regressions` 使用本地已缓存的基线镜像，运行管理 scope 的状态码验证，再核对委派管理员的 Protocol Mapper 权限、DCR 注册策略及 FGAP v2 客户端和会话统计可见性。测试报告中的权限判断基于实际 HTTP 响应和持久化结果。

全量场景位于手写的 `Full*.cs`；生成的 `LiveRoutes.g.cs` 仅分派调用。`LiveLedger` 要求成功 SDK 响应及已通过的业务断言，未完成项非空即失败。验收数量、协议效果、排除项及执行时间见 [真实验收](contracts/full-live-acceptance.md)，不重复维护在本页。

`Check-FullAcceptance.cs` 核对源码指纹、版本、路线和唯一完整的业务记录；`Test-AcceptanceGate.cs` 在副本中注入十四类缺陷，验证缺失、重复、失败、空证明、过期代码、错误模式/排除项及缺少权限撤销、支持策略或平台 gate 业务守卫证明均被拒绝。CI 的 [verify.yaml](../.github/workflows/verify.yaml) 运行 Windows/Linux 常规及原生检查，并按两条路线执行真实 PostgreSQL 托管/AOT 验收。
