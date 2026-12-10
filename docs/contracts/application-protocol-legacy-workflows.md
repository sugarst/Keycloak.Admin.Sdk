# 应用协议选定工作流验收

固定 Keycloak 26.8.1；验证输入指纹 `1f33f7e826c2a17cfc66940f8d8e9615835d7c84d212f5f9a89c8994ca49302c`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [ef46d088ecfa](application-protocol-evidence/ef46d088ecfac492999db50fcb4a38bcd4f82c8f14553696ce1916b435c707a7.json) |
| native-aot | 20/20 | [bd398171c411](application-protocol-evidence/bd398171c411a36a978693f6f8986b25c80db42e6b80c7d906ba09e367e0df3b.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端；未验证能力不会继承这些结果。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
