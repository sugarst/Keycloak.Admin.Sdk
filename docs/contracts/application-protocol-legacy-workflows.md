# 应用协议选定工作流验收

固定 Keycloak 26.8.1；验证输入指纹 `3f3c98a0d307cf37054154e4aa30e3571308f4f0212d52cb3afafb9d8d33569d`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [6edd9ecabe25](application-protocol-evidence/6edd9ecabe256bf0de159f01665dc11a5483859c119dc87a34d5fe86d17d67f7.json) |
| native-aot | 20/20 | [c0a12da512a2](application-protocol-evidence/c0a12da512a2bee2c5686d9c7f13cc7f00288fb9c7899fd54e0590ae305704ad.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端；未验证能力不会继承这些结果。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
