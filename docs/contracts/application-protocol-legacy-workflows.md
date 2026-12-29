# 兼容应用协议工作流验收

固定 Keycloak 26.8.4，验证输入指纹 `d39dc86b1f496eb5bb98a25d85d70c5252f8770d29719007917fddaca3673bd9`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [7a9cc0b424f0](application-protocol-evidence/7a9cc0b424f08a0785c953397636e08175cc3db7075a19a3d99258fd83479bad.json) |
| native-aot | 20/20 | [5922692454a1](application-protocol-evidence/5922692454a1d5b818c67a33a1ef5b9cc65c60973aa204b043b534dc95f3db3c.json) |

覆盖 FGAP v1 下的旧版令牌交换、授权模拟身份和旧版身份代理令牌访问。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
