# 兼容应用协议工作流验收

固定 Keycloak 26.8.3，验证输入指纹 `e4553946b5cc3f6657d05ce67e18579963dfa340ac6ac36d1b53293e9e076146`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [b0b2635f6f83](application-protocol-evidence/b0b2635f6f83181f6247a3e86cb29a35743d0aa9cfa20077003306a40620af9c.json) |
| native-aot | 20/20 | [820b14b54d92](application-protocol-evidence/820b14b54d929883e220e83e0e54e27fc0bac37fbb89cd5c9009b0aec90d2189.json) |

覆盖 FGAP v1 下的旧版令牌交换、授权模拟身份和旧版身份代理令牌访问。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
