# 应用协议选定工作流验收

固定 Keycloak 26.8.3，验证输入指纹 `e4553946b5cc3f6657d05ce67e18579963dfa340ac6ac36d1b53293e9e076146`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 435/435 | [8b78b4d0ad6f](application-protocol-evidence/8b78b4d0ad6f65eecaa156ec8a0f4b30b1ac78335783e0f475910be29834a09b.json) |
| native-aot | 392/392 | [e85845eb5c45](application-protocol-evidence/e85845eb5c45e921bbec8382e95fdf522d02c0e32eac3f37b022b4657293ed9b.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
