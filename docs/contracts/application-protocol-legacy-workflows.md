# 应用协议选定工作流验收

固定 Keycloak 26.8.1；验证输入指纹 `8655ef22bfd21cdb8d36eba86c975a5af66b9fa8e4435f64095e6969b0481e71`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [a088f2536f0d](application-protocol-evidence/a088f2536f0ddab16217eb5413e2faca68803d9fa3583103b5980d6471897690.json) |
| native-aot | 20/20 | [74aac0459220](application-protocol-evidence/74aac0459220a06015078474557a0dcb8b8a428dd9664dfd834f65491384f571.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端；未验证能力不会继承这些结果。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
