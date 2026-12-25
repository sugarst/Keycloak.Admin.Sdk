# 兼容应用协议工作流验收

固定 Keycloak 26.8.4，验证输入指纹 `c20e8cd641ae8b01a17e6082203aa7f4260b2ca24e7583d55cc6f2ca7b166aa1`。

| 运行模式 | 业务断言 | 不可变证据 |
| --- | --- | --- |
| managed | 20/20 | [ba7a31e18299](application-protocol-evidence/ba7a31e1829970a862fe33c3e3b091ec413bffa3397447026a107e462f425213.json) |
| native-aot | 20/20 | [43b0565b29d2](application-protocol-evidence/43b0565b29d2dc9ffe5426c952fe8ac5bf272ceded24c5d6910e33522d553d65.json) |

覆盖 FGAP v1 下的旧版令牌交换、授权模拟身份和旧版身份代理令牌访问。两个运行模式均在隔离容器网络实际调用固定服务端。

报告不自行晋升（`promoted=false`）。独立工具依据审阅计划、全部验收标准和当前输入，为明确运行模式/RID 生成支持配置。稳定与非稳定能力分别晋升。当前应用覆盖与责任边界由 [全能力矩阵](platform-capability-matrix.md) 和完整发布门禁共同确定。
