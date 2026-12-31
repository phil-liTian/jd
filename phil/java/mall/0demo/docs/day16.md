# Day16：索引原理与联合索引

对应30天学习计划第16天。源码位于 `com.phil.learning.day16`，可在 IDEA 直接运行 `Day16Main.main`；重点类为 `Day16Main`。

```bash
bash run.sh day16
bash run.sh day16 live  # 先启动所需中间件
```

## 理解代码

索引为 (user_id,status,create_time)。演示左前缀过滤、覆盖投影与需要 amount_cents 的查询。InnoDB 主键索引叶子存行，二级索引叶子带主键；回表是二级索引找到主键后再取行。

## 调试与验收

断点放在执行 EXPLAIN 前。记录 key/rows/Extra，对比只查询索引字段与查询 amount_cents。画 B+ 树时标出根、内部节点、叶子、相邻叶子链接；范围查询沿叶子顺序访问。

## 容易混淆的地方

缺少最左列不代表任何情况下绝不使用索引，可能全索引扫描或优化器使用其他策略。索引下推是在存储引擎层先过滤可由索引判断的条件，与覆盖索引不同。

## 运行边界

默认 H2 仅演示执行计划操作；只有 MySQL live 才能观察 InnoDB 的覆盖/回表行为。SQL 文件：labs/mysql/day16.sql。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
