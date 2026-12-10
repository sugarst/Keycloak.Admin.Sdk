# 兼容应用协议工作流验收

固定 Keycloak 26.8.2，验证输入指纹 `45563ed0523f07ed4311d964488ed8619644d1f771afbf5db0107c7dd041dca5`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [5ca0cd38dbd9](application-protocol-evidence/5ca0cd38dbd9a2b5fa617ee9d8ab81bcecf4ecf2224ea1153d02ff7e92622be4.json) |
| native-aot | 20/20 | [8d82303801c9](application-protocol-evidence/8d82303801c9a9dc8ed8f2b0854d97e389377de21fc99bcd4d04b60c1b767f00.json) |

覆盖 FGAP v1 下的旧版令牌交换、授权模拟身份和旧版身份代理令牌访问。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
