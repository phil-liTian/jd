# 领券记录与统计表自增主键改造设计

## 范围

以下 7 张表实体的主键 `id` 从 UUID 字符串改为 MySQL 自增 `Long`：

- `EDGetCouponRecord`
- `UserEDGetCouponRecord`
- `UserGetCouponRecord`
- `DailySendCouponStatistics`
- `TotalSendCouponStatistics`
- `DailyVerifyStatisticsV2`
- `TotalVerifyStatisticsV2`

同步调整：

- 所有以这些实体主键为泛型参数的 Repository（`String` → `Long`）
- 基线建表 DDL（`docs/ddl/coupon_ext.sql`）中对应表的 `id` 列

不提供存量表迁移 SQL（假定环境可重建或尚未依赖旧 UUID 主键）。

## 实现

- 实体使用 `@TableId(type = IdType.AUTO)` 和 `Long id`。
- Repository 主键泛型由 `String` 改为 `Long`，覆盖：
  - coupon-api：`EDGetCouponRecordRepository`、`UserEDGetCouponRecordRepository`、`UserGetCouponRecordRepository`、`DailySCStatisticsRepository`、`TotalSCStatisticsRepository`、`DailyVerifyStatisticsV2Repository`、`TotalVerifyStatisticsV2Repository`
  - mp：`UserEDGetCouponRecordRepository`、`UserGetCouponRecordRepository`、`DailySCStatisticsRepository`、`TotalSCStatisticsRepository`、`DailyVerifyStatisticsV2Repository`、`TotalVerifyStatisticsV2Repository`
  - ts：`DailySCStatisticsRepository`、`TotalSCStatisticsRepository`、`DailyVerifyStatisticsV2Repository`、`TotalVerifyStatisticsV2Repository`
- Mapper 继续使用 `BaseMapper<Entity>`（ts 侧统计表 Mapper 无独立 XML/DTO），无需额外映射。
- 写入点不设置 `id`，由 MySQL 生成。
- `UserGetCouponRecord` 基线 DDL 已是 `BIGINT AUTO_INCREMENT`，仅对齐实体与注释；其余 6 张表 DDL 的 `id` 由 `VARCHAR(64)` 改为 `BIGINT NOT NULL AUTO_INCREMENT`。

## 不改

- 业务唯一键（`Only`、`MallID+PICMID+...` 等）及按业务键查询/更新逻辑。
- 对外 API 契约（这些表主键不作为对外业务标识暴露）。
- MP Repository 中 `_id` 条件字段名（Mongo 残留，与本次主键类型无关）。

## 验证

- 搜索确认上述 7 个实体不存在 `IdType.ASSIGN_UUID`、`private String id`，以及 `ExtCardVoucherBaseRepository<..., String>`。
- 编译受影响模块。
- 校验 `docs/ddl/coupon_ext.sql` 中对应表 `id` 均为 `BIGINT ... AUTO_INCREMENT`。
