# 应用协议选定工作流验收

固定 Keycloak 26.8.4，验证输入指纹 `d39dc86b1f496eb5bb98a25d85d70c5252f8770d29719007917fddaca3673bd9`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 437/437 | [8285cb2763a1](application-protocol-evidence/8285cb2763a18aba72fa0c8f121030ac18be11f66758bd4d5208a38e2c5fcae6.json) |
| native-aot | 394/394 | [41bd5aeda003](application-protocol-evidence/41bd5aeda003a1c298d2e0074134c62b707c5d2f78a27fcb7037622fae9c6835.json) |

覆盖安全登录、PAR、客户端委托、AuthZen、SCIM、账户、注册、UMA 共享与授权、Client Admin v2、管理端 OpenAPI、Docker 令牌、DPoP、身份代理和 SSF 的选定流程。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
