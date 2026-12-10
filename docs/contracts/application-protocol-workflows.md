# 应用协议选定工作流验收

固定 Keycloak 26.8.1；验证输入指纹 `1f33f7e826c2a17cfc66940f8d8e9615835d7c84d212f5f9a89c8994ca49302c`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 434/434 | [4e931893485c](application-protocol-evidence/4e931893485c8a105de545b044d082893a845b6515577b81b96de65fca75aa61.json) |
| native-aot | 391/391 | [cdad34daadee](application-protocol-evidence/cdad34daadeefad43ef9c33f9cd8a22c1328f69b050d88992ae6460f48979e4f.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端；未验证能力不会继承这些结果。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
