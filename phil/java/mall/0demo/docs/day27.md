# Day27：链路追踪与 Elasticsearch

对应30天学习计划第27天。源码位于 `com.phil.learning.day27`，可在 IDEA 直接运行 `Day27Main.main`；重点类为 `Day27Main`。

```bash
bash run.sh day27
bash run.sh day27 live  # 先启动所需中间件
```

## 理解代码

订单日志与Feign请求头传递同一X-Trace-Id，用户服务读取并校验。ES mapping为orderId/status keyword、title text、amount long；DSL组合term过滤、范围过滤与match全文检索。

## 调试与验收

默认验证跨HTTP traceId并打印DSL；live 创建随机索引、写订单、refresh后查询命中并删除本次索引。term匹配精确值，match按字段分析器检索，不应拿term直接假定对text做全文匹配。

## 容易混淆的地方

traceId请求头只是传播机制，不等于部署了完整追踪后端。Boot3生态通常使用Micrometer Tracing；计划中的Sleuth是旧体系。ES适合检索/聚合，MySQL适合事务与关系约束；需设计CDC或outbox同步而不是双写假定强一致。

## 运行边界

live 启动compose search profile，ES_URL默认19200。实验ES关闭鉴权仅用于本机学习。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
