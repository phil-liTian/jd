# GetXGZDSignList：MongoDB 索引与性能说明

适用接口：`Activity/GetXGZDSignList`。查询实现位于 `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionOrderRepo.cs` 的 `GetXGZDOrderList`。**本文只说明建索引方案；未在数据库执行建索引。**

## 当前查询

接口仅查询订单中已写入 `ActivitySessionStartTime` 的记录，不处理没有该字段的历史订单。按请求时刻向前推三年，统一要求活动场次开始时间不早于该时刻；活动记录的取消、退款分支也受此限制，即将开始的未来场次不设三年后的上限。按 `MallID`、`UserID`、`IsShow != 2`、订单状态及时间条件筛选，直接按 `ActivitySessionStartTime` 排序，再按订单 ID 倒序稳定排序，最后分页。即将开始默认按活动时间升序，活动记录默认降序；`OrderField` 可指定升序或降序。

周期性活动按活动开始时间排序和分组是产品需求，此文不调整分组规则。列表查询没有与报名记录联表，也不再为历史订单按 `SessionDay` 或报名时间计算排序值。

## 建议的索引

先在目标环境确认 `SP_Mall` 中的真实订单集合名、订单 ID 的 BSON 字段名及已有索引。下面的集合名是**占位符**，`_id` 只是订单 ID 字段的示例；检查实际映射后再执行建索引：

```javascript
db.getCollectionNames().filter(name => name.toLowerCase().includes("promotionorder"))
db.getCollection("<实际订单集合名>").getIndexes()

// 下面假设订单 ID 在 MongoDB 中映射为 _id；如果是其他字段，需替换。
db.getCollection("<实际订单集合名>").createIndex(
  { MallID: 1, UserID: 1, ActivitySessionStartTime: 1, _id: -1 },
  { name: "idx_xgzd_time_asc" }
)
db.getCollection("<实际订单集合名>").createIndex(
  { MallID: 1, UserID: 1, ActivitySessionStartTime: -1, _id: -1 },
  { name: "idx_xgzd_time_desc" }
)
```

`MallID` 与 `UserID` 是等值条件，放在复合索引前面；时间字段对应筛选范围与排序方向；同一时间下按订单 ID 倒序。当前两种时间方向都要求订单 ID 倒序，因此需要评估升序和降序各一个索引：单个索引反向扫描会同时反转两个排序字段的方向，不能同时覆盖现有的两种顺序。已有相同或适用的索引时不要重复创建。

不必再单独为此接口添加 `{ MallID: 1, UserID: 1 }`：上述两个复合索引已有此前缀。`IsShow != 2` 及状态筛选涉及非等值条件、多个 `$or`，暂不额外为每种状态建索引；是否需要调整索引，以实际查询计划为准。两个索引都增加订单写入成本与存储占用，可根据实际调用的排序方向和流量决定是否都部署。

## 加索引之后的性能边界

现在直接对持久化的 `ActivitySessionStartTime` 过滤和排序，已去掉之前的 `$addFields`、`$dateFromString` 以及对计算字段的内存排序。**在查询计划实际选用适配的复合索引时**，常用列表的排序成本会降低，但不能仅凭创建索引就保证每种筛选都没有 `SORT`：活动记录还包含取消／退款的 `$or` 状态分支，优化器可能选择别的访问路径。

此外，深页仍使用 `skip`，跳过前面较多条结果需要额外读取；订单很多时仍可能慢。若深页是常见场景，可考虑基于最后一条记录的 `ActivitySessionStartTime + 订单 ID` 做游标分页，届时应重新核对接口分页约定与索引。

## 验证步骤

1. 查看真实集合的 `getIndexes()`，核对数据库、字段名、现有索引；不要把文档里的占位符直接用于生产。
2. 在目标环境对**完整的真实查询条件**分别测试即将开始／活动记录、升序／降序，使用 `explain("executionStats")` 观察 `winningPlan` 是否走目标索引、有无额外 `SORT`，比较 `totalKeysExamined`、`totalDocsExamined`、`nReturned` 和耗时。还要比较第一页与较深页。
3. 对有较多订单的账号测试；索引收益和成本取决于现有索引、数据分布和状态筛选。本文不包含真实数据库的压测或执行计划结果。
