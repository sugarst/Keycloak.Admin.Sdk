# 应用协议选定工作流验收

固定 Keycloak 26.8.1；验证输入指纹 `3f3c98a0d307cf37054154e4aa30e3571308f4f0212d52cb3afafb9d8d33569d`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 434/434 | [6b6d3cdf1b2a](application-protocol-evidence/6b6d3cdf1b2a694365a4d76a9aedeb0f91112be89e69ef517f6121aa7f6e7586.json) |
| native-aot | 391/391 | [890f437470fe](application-protocol-evidence/890f437470fe8d1412e97179ab32cb3c62a10fdec8d1827f8ace9f239a6c4c69.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端；未验证能力不会继承这些结果。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
