# Day22：Kafka 与可靠消息

对应30天学习计划第22天。源码位于 `com.phil.learning.day22`，可在 IDEA 直接运行 `Day22Main.main`；重点类为 `Day22Main`。

```bash
bash run.sh day22
bash run.sh day22 live  # 先启动所需中间件
```

## 理解代码

OrderStore 将订单和outbox插入放进同一事务。发布成功后才标 sent；崩溃窗口可能重复投递，因此消费者先插入唯一 event_id 再写通知，两个操作同事务。

## 调试与验收

本地模拟重复事件，通知仍只有1条；毒消息模拟3次后放入死信列表。live 创建专属单分区topic、acks=all+幂等生产者，确认后标outbox；手动消费位点在数据库提交后 commitSync。真实接收两条相同业务事件，通知只写一次。

## 容易混淆的地方

生产者确认、Broker持久化/副本配置、消费者确认是三个边界。Kafka幂等生产者不保证业务重试不会重复。顺序是分区内顺序，可按订单ID作为分区key。单节点实验replication=1不能验证副本容灾。

## 运行边界

默认无Broker；live 使用Kafka，实验结束删除本次随机topic。死信可靠方案：带attempt/原topic/原offset/原因的重试消息，超过上限发DLQ并等待确认，再提交源offset；重试不得自动重放非幂等副作用。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
