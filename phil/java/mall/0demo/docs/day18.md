# Day18：事务、锁与 MVCC

对应30天学习计划第18天。源码位于 `com.phil.learning.day18`，可在 IDEA 直接运行 `Day18Main.main`；重点类为 `Day18Main`。

```bash
bash run.sh day18
bash run.sh day18 live  # 先启动所需中间件
```

## 理解代码

用两个 JDBC 连接：读事务先读余额，另一个连接更新并提交，再读取。RC 每条语句建立快照，RR 普通一致性读通常复用事务快照。扣款后 rollback 验证余额恢复。

## 调试与验收

在 compare 的第二次 SELECT 设断点。MySQL 双终端手册演示 FOR UPDATE 当前读、无索引过滤扩大扫描/锁范围，以及两个事务反向拿锁造成死锁。每个实验最后 COMMIT/ROLLBACK。

## 容易混淆的地方

MVCC 依赖 undo 版本与 read view；redo 用于崩溃恢复，undo 用于回滚和历史版本。RR 间隙/next-key 锁保护范围，但普通快照读与锁定读不同。无索引更新可能锁大量记录，不能一概称为“永久锁全表”。

## 运行边界

默认 H2 验证隔离与回滚；InnoDB 锁/MVCC 必须 MySQL live + labs/mysql/day18.sql。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
