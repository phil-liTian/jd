# Day19：Redis 五种结构与持久化

对应30天学习计划第19天。源码位于 `com.phil.learning.day19`，可在 IDEA 直接运行 `Day19Main.main`；重点类为 `Day19Main`。

```bash
bash run.sh day19
bash run.sh day19 live  # 先启动所需中间件
```

## 理解代码

String 验证码、Hash 用户字段、List 消息列表、Set 标签去重、ZSet 排行榜。live 用 Redisson 的相应 API 操作随机前缀实验 key，最后清理自己的 key。

## 调试与验收

观察同标签添加两次后 Set 大小1、排行榜第一名李四、验证码剩余 TTL。用 redis-cli INFO persistence / INFO memory 查看服务配置，不通过示例修改全局配置。

## 容易混淆的地方

过期删除包括惰性和定期处理；内存淘汰是在达到 maxmemory 后按策略处理，并非所有 key 到期一起扫描。RDB 是时间点快照，AOF 记录写操作；fsync 策略影响持久性/性能，AOF 不等于绝对不丢数据。

## 运行边界

默认是 Java 集合用途对照；live 才是 Redis。compose 用 appendonly yes、128MB 与 allkeys-lru；学习服务不保存真实业务数据。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
