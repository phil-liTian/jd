# CouponLifeCycle Auto ID Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 CouponLifeCycle 主键从 UUID 字符串改为 MySQL 自增 Long。

**Architecture:** 使用 MyBatis-Plus `IdType.AUTO` 直接获取 MySQL 自增值。同步实体、Repository 泛型和基线建表 DDL；存量迁移 SQL 仅在最终回复中提供。

**Tech Stack:** Java 17、MyBatis-Plus、MySQL、Maven

---

### Task 1: 调整主键类型

**Files:**
- Modify: `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/CouponLifeCycle.java`
- Modify: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/CouponLifeCycleRepository.java`
- Modify: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/CouponLifeCycleRepositoryEs.java`
- Modify: `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/coupon/CouponLifeCycleRepository.java`
- Modify: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/record/CouponLifeCycleRepository.java`

- [ ] 将实体主键改为 `@TableId(type = IdType.AUTO) private Long id;`。
- [ ] 将四个 Repository 的主键泛型从 `String` 改为 `Long`。
- [ ] 搜索确认不存在 `CouponLifeCycle, String` 和生命周期主键字符串 DTO。

### Task 2: 调整基线 DDL

**Files:**
- Modify: `docs/ddl/coupon_ext.sql:183`

- [ ] 将 `id` 列改为 `BIGINT NOT NULL AUTO_INCREMENT COMMENT '主键(自增)'`。
- [ ] 确认主键约束仍为 `PRIMARY KEY (id)`。

### Task 3: 验证

- [ ] 运行受影响模块编译：`mvn -pl mc-coupon-api-repository,mc-cardvoucher-ts-repository,mc-cardvoucher-mp-repository -am compile -DskipTests`。
- [ ] 检查最终 diff 仅包含批准范围和设计/计划文档。
