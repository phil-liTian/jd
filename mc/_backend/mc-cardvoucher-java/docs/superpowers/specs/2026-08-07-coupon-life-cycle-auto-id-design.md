# CouponLifeCycle 自增主键改造设计

## 范围

- `CouponLifeCycle.id` 从 UUID 字符串改为 MySQL 自增 `Long`。
- 所有以 `CouponLifeCycle` 主键为泛型参数或 DTO 字段的类型同步改为 `Long`。
- 建表 DDL 改为 `BIGINT AUTO_INCREMENT`。
- 提供存量表迁移 SQL，不迁移或保留旧 UUID 值。

## 实现

- 实体使用 `@TableId(type = IdType.AUTO)` 和 `Long id`。
- `CouponLifeCycle` Repository 的主键泛型由 `String` 改为 `Long`。
- Mapper 继续使用 `BaseMapper<CouponLifeCycle>`，无需额外映射。
- 当前生命周期响应 DTO 不包含生命周期主键，因此不修改；若发现表示该主键的 DTO 字段，则改为 `Long`。
- 所有写入点保持不设置 `id`，由 MySQL 生成。

## 数据迁移

UUID 无法映射为等价的自增整数。迁移 SQL删除旧主键列并新增自增主键列，已有行按 MySQL 执行顺序获得新 ID。业务关联使用 `CVIID` 等字段，不依赖旧生命周期 UUID。

## 验证

- 搜索确认不存在 `CouponLifeCycle, String` 或生命周期 UUID 赋值。
- 编译受影响模块。
- 校验 DDL 中 `CouponLifeCycle.id` 为 `BIGINT AUTO_INCREMENT`。
