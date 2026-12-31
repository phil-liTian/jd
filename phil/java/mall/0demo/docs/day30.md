# Day30：综合迷你微服务与复盘

对应30天学习计划第30天。源码位于 `com.phil.learning.day30`，可在 IDEA 直接运行 `Day30Main.main`；重点类为 `Day30Main`。

```bash
bash run.sh day30
bash run.sh day30 live  # 先启动所需中间件
```

## 理解代码

本地真实链路：Spring Cloud Gateway→订单HTTP服务→OpenFeign用户HTTP服务→H2订单/outbox事务→单线程异步通知→唯一事件ID去重。live 改成Nacos发现、MySQL、Redis用户缓存与Kafka投递/消费。

## 调试与验收

验收401/400/200/409；重复请求返回同一订单ID；同键不同金额冲突；新增订单和通知各1条；响应与跨服务日志traceId一致。所有服务默认临时端口，结束关闭。MiniServiceMain可拆分成三个独立进程。

## 容易混淆的地方

默认同JVM多HTTP服务便于调试；不把本地执行器称作真实MQ。容器mini使用Compose DNS发现，Java day30 live使用Nacos。outbox与消费者仍是教学单worker，需生产级重试/告警/租约认领；ES索引与完整追踪后端在Day27独立练习。

## 运行边界

先运行本地，再启动中间件跑live。综合容器对外18080，接口body为requestKey,userId,amountCents。requests-mini.http提供调试请求。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
