# Database Guidelines

## 基础

- 所有 Repository 继承 `BaseRepository<TEntity, TKey>`，使用 `photobonusMongoTemplate`
- 查询必须加 `biz_status = BizStatusEnum.NORMAL.getCode()` 过滤软删除记录
- 用 `generateNormalQuery()` 作为查询起点
- 分页必须有 `sort()`，禁止裸 `limit()`
- 关键读用 `get(query, ReadPreference.primaryPreferred())`

## Update 规则（按模块区分）

**mp-core**：有登录上下文，必须用 `AuthRepUtil.buildUpdate()`，自动填充 updator_id/updator/update_time：
```java
Update update = AuthRepUtil.buildUpdate(); // ✅ mp-core
update.set("status", status);
```

**task-core / service-core / api-core**：无登录上下文，直接 `new Update()`，手动设 update_time：
```java
Update update = new Update(); // ✅ task/service/api-core
update.set("consume_status", consumeStatus);
update.set("update_time", LocalDateTime.now());
```

原子更新用 `findOneAndUpdate`；嵌套字段用点号：`update.set("receipt_info.amount", val)`

## 常用 Query 模式

```java
// 标准查询
Query query = generateNormalQuery();
query.addCriteria(where("mall_id").is(mallId));

// lastId 分页
if (request.getLastId() > 0L) {
    query.addCriteria(where("_id").lt(request.getLastId()));
}

// 时间范围
criteria.andOperator(where("create_time").gte(start), where("create_time").lte(end));

// 数组元素匹配
query.addCriteria(where("receipt_info.shop_info").elemMatch(where("shop_id").is(shopId)));
```

## 实体设计

- 字段命名 Java `camelCase` → MongoDB `snake_case`（用 `@Field("order_no")`）
- 基础字段：`id / bizStatus / createTime / updateTime / creatorId / creator / updatorId / updator`
- 同一实体多层访问时，各层（mp/task/service）分别建自己的 Repository 继承各自 BaseRepository

## ❌ 常见错误

- 忘加 `biz_status` 过滤
- mp-core 用 `new Update()` 漏填审计字段
- 分页无 `sort()` 导致结果不稳定
- `update_time` 未设置
