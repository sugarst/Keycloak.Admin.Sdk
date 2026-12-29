# 发布记录与保存规则

## 提交到 Git

| 内容 | 位置 | 维护方式 |
| --- | --- | --- |
| 版本、目标 Keycloak、固定来源和工具链 | `contracts/baseline.json` 及派生文件 | 修改基线后同步、校验 |
| 每版变化、兼容性和已知问题 | [CHANGELOG.md](../../CHANGELOG.md) | 准备候选时更新，实际发布后补充状态 |
| 每次成功候选的来源、包哈希和验收摘要 | `<packageVersion>/<sourceFingerprint>.json` | `Release.cs` 全部门禁通过后自动生成，与候选目录的 manifest 一致 |
| 当前契约、支持范围和验收证据 | `contracts/`、`docs/contracts/` | 随代码一起提交；历史候选记录在升级时保留 |

记录中的 `keycloakSourceCommit` 是上游 Keycloak 提交；`sdkCommit` 是命令启动时的 SDK HEAD。`sdkWorkingTreeDirty=true` 表示启动时有未提交文件，或重建改变了验收输入，此时不能仅凭该提交还原候选，应结合 `sourceFingerprint` 和提交后的源码检查。命令生成的报告和记录可在后续提交保存，不要求记录包含自身提交的哈希。

迁入的旧记录保留原始 schema 1：其中 `sourceCommit` 指 Keycloak 上游提交，未记录 SDK HEAD。新流程使用 schema 2，明确区分两者，不为历史记录补造来源信息。

候选状态固定为 `local-candidate`、`published=false`，表示执行验收时的历史快照；后续实际 NuGet 发布另存 `publication.json`，不回写旧候选状态。相同版本、不同源码指纹各保留一份；相同指纹重跑更新该记录，Git 保留修改历史。失败不会写入本次成功记录，已有记录只代表其对应的历史成功执行。

维护者明确要求跳过测试、仅替换图标时，另存 `metadata-only-repack` 记录。它使用现有 Release 程序集执行 `pack --no-build --no-restore`，记录保留的二进制哈希、图标来源、最新包 SHA-256 及 `testsRun=false`；`allGatesPassed=false` 表示本轮未执行完整发布门禁，历史成功候选仍按原指纹保留。

`26.8.1-preview.2` 两个包已由维护者手动发布至 NuGet，见[实际发布记录](26.8.1-preview.2/publication.json)。候选记录仍保留运行验收时的原始状态；公开包与本地候选的文件哈希分别记录，未知信息不作推断。

`26.8.1-preview.3` 四个包已由维护者手动发布，NuGet 官方元数据确认四个版本均已公开列出，见[中英文发布说明](26.8.1-preview.3/release-notes.md)。历史候选仍保留验收时的状态，候选包哈希不直接当作 NuGet 服务端签名后包的哈希。

`26.8.2.1` 四个系列包已由维护者手动上传 NuGet.org；官方注册信息、搜索索引及公开包下载已核验。见[实际发布记录](26.8.2.1/publication.json)及[中英文说明](26.8.2.1/release-notes.md)。记录分别保存 NuGet 签名后 SHA-256/SHA-512 和原始候选哈希，并核验包内容、统一图标、双语说明及签名。首次 [GitHub 发布回执](26.8.2.1/github-release.json) 和候选清单保留原始历史状态。

`26.8.3` 的四个包已由维护者手动发布至 NuGet.org。查看[中英文说明及下载链接](26.8.3/release-notes.md)、[NuGet 发布记录](26.8.3/publication.json)和[GitHub 发布回执](26.8.3/github-release.json)。原始验收清单保留构建时的状态。

`26.8.3.1` 的四个包已由维护者手动发布至 NuGet.org。查看[中英文说明及下载链接](26.8.3.1/release-notes.md)、[NuGet 发布记录](26.8.3.1/publication.json)和[GitHub 发布回执](26.8.3.1/github-release.json)。原始验收清单保留构建时的状态。

`26.8.4` 的四个包已由维护者手动发布至 NuGet.org。查看[中英文说明及下载链接](26.8.4/release-notes.md)、[NuGet 发布记录](26.8.4/publication.json)和[GitHub 发布回执](26.8.4/github-release.json)。原始验收清单保留构建时的状态。

`26.8.4.1` 的四个包已由维护者手动发布至 NuGet.org。查看[中英文说明及下载链接](26.8.4.1/release-notes.md)、[NuGet 发布记录](26.8.4.1/publication.json)和[GitHub 发布回执](26.8.4.1/github-release.json)。原始验收清单保留构建时的状态。

## 单独保存的制品

`.nupkg`、`.snupkg`、完整日志、TRX、Cobertura、缓存和 AOT 二进制继续由 `.gitignore` 排除。本地候选位于 `artifacts/releases/<packageVersion>/<sourceFingerprint>/`，清理前如需保存，应复制到长期制品存储。CI 会上传候选及测试附件，但 CI 附件会按保留策略过期，不能作为唯一的长期存档。

## 实际发布时

1. 提交并推送版本说明和验收通过的代码，核对候选的源码指纹与该候选全部包的 SHA-256（preview.3 为四包）。
2. 发布明确选定的包后，在该版本目录补充 `publication.json`，记录发布时间、NuGet 源及该次发布全部包的链接、SHA-256、对应候选文件、SDK 提交和版本标签；同时更新 CHANGELOG 状态。上传失败或未上传时保留候选状态。
3. 为实际发布的 SDK 源码创建 `v<packageVersion>` 标签，将原始包、manifest 和完整验收材料保存为对应 Release 附件或长期制品；实际发布记录保持历史事实，后续修复使用新版本。

构建、提交、推送和创建候选记录均不会自动上传 NuGet。命令和门禁见 [单基线升级与发布](../single-target-workflow.md#发布候选验收)。
