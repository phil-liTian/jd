# Day17：EXPLAIN 与慢 SQL 改写

对应30天学习计划第17天。源码位于 `com.phil.learning.day17`，可在 IDEA 直接运行 `Day17Main.main`；重点类为 `Day17Main`。

```bash
bash run.sh day17
bash run.sh day17 live  # 先启动所需中间件
```

## 理解代码

五组对比：日期函数改范围、前导模糊改等值、深分页改游标、投影/排序调整、OR 改 UNION。每次优化先确认结果和业务语义，再分析计划。

## 调试与验收

记录 type/key/key_len/rows/filtered/Extra。Using filesort 表示额外排序，不等于一定写磁盘；Using temporary 表示需要临时结果。EXPLAIN 是估计，EXPLAIN ANALYZE 会真实执行查询。

## 容易混淆的地方

第4组示例更改了输出和排序需求，需要业务允许；OR 改 UNION 也不保证更快。字符列用数字参数可能触发隐式转换，类型与列保持一致。不要背成“函数、范围、OR 一律索引失效”。

## 运行边界

默认 H2；真实优化器观察使用 MySQL live，SQL 文件：labs/mysql/day17.sql。小数据可能更适合全表扫描。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
