# 应用协议选定工作流验收

固定 Keycloak 26.8.2，验证输入指纹 `45563ed0523f07ed4311d964488ed8619644d1f771afbf5db0107c7dd041dca5`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 434/434 | [3c8e8beea355](application-protocol-evidence/3c8e8beea355b9a827ca96174efa339672988a66f01fbfedcac5da1dfe9fd30b.json) |
| native-aot | 391/391 | [5c5a81602246](application-protocol-evidence/5c5a81602246f9badfa796ce76d87d35e5a0f719f61d243ce6aed81b0cb32950.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
