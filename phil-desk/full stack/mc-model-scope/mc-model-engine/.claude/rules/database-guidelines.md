# Database Guidelines

## 基础

- 所有 Repository 继承 `BaseRepository<TEntity, TKey>`，使用 `photobonusMongoTemplate`
- 查询必须加 `biz_status = BizStatusEnum.NORMAL.getCode()` 过滤软删除记录
- 用 `generateNormalQuery()` 作为查询起点
- 分页必须有 `sort()`，禁止裸 `limit()`
- 关键读用 `get(query, ReadPreference.primaryPreferred())`

## Update 规则（按模块区分）

**mp**：有登录上下文，必须用 `AuthRepUtil.buildUpdate()`，自动填充 updator_id/updator/update_time：
```java
Update update = AuthRepUtil.buildUpdate(); // ✅ mp
update.set("status", status);
```

**task / service**：无登录上下文，直接 `new Update()`，手动设 update_time：
```java
Update update = new Update(); // ✅ task/service
update.set("consume_status", consumeStatus);
update.set("update_time", LocalDateTime.now());
```

原子更新用 `findOneAndUpdate`；嵌套字段用点号：`update.set("routes.amount", val)`

## 常用 Query 模式

```java
// 标准查询
Query query = generateNormalQuery();
query.addCriteria(where("mall_id").is(mallId));

// offset 分页
query.with(Sort.by(Sort.Direction.DESC, "_id"));
query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);

// 时间范围
criteria.andOperator(where("create_time").gte(start), where("create_time").lte(end));

// 数组元素匹配
query.addCriteria(where("routes.shop_id").elemMatch(where("shop_id").is(shopId)));
```

## 分页约定（pageIndex/pageSize + offset）

mp 管理后台列表查询统一用 `pageIndex/pageSize` + `skip/limit` offset 分页，**totalCount 必须真实查询**——先用与列表一致的过滤条件 `super.count(query)` 拿总数，`totalCount > 0` 才 `skip/limit` 查当前页数据，保证分页总数正确。前端总条数、分页控件依赖该值。

```java
// Repository：过滤条件抽成共用方法（不含 sort/skip/limit，供 count 与列表查询共用）
private Query buildPageQuery(Integer status, Integer type) {
    Query query = generateNormalQuery();
    if (status != null) {
        query.addCriteria(where("status").is(status));
    }
    if (type != null) {
        query.addCriteria(where("type").is(type));
    }
    return query;
}

// Repository：先 count 后分页，totalCount == 0 时不查列表；Repository 直接返回 Pager
public Pager<ModelEngineXxx> getPageList(Integer status, Integer type, int pageIndex, int pageSize) {
    Query query = buildPageQuery(status, type);
    long totalCount = super.count(query);
    Pager<ModelEngineXxx> pager = new Pager<>(pageIndex, pageSize);
    if (totalCount > 0) {
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.skip((long) (pageIndex - 1) * pageSize);
        query.limit(pageSize);
        pager.setData(super.getList(query));
        pager.setTotalCount(totalCount);
    }
    return pager;
}

// Service：拿到实体 Pager 后映射成 Vo Pager，totalCount 透传
public Pager<XxxVo> getPageList(XxxPageListRequest request) {
    Pager<XxxVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
    Pager<ModelEngineXxx> pager = xxxRepository.getPageList(
            request.getStatus(), request.getType(),
            request.getPageIndex(), request.getPageSize());
    if (pager.getTotalCount() > 0) {
        voPager.setData(XxxMapping.INSTANCE.toVoList(pager.getData()));
        voPager.setTotalCount(pager.getTotalCount());
    }
    return voPager;
}
```

> **排序方向**：Plan/Subscription 等按 `_id` 降序（`Sort.Direction.DESC`，新数据在前）；能力域 Capability 按 `_id` 升序（`Sort.Direction.ASC`）。按业务列表展示需要选择，无强制统一方向。
>
> **`BasePageRequest` 仍保留 `lastId` 字段**，但当前所有 `getPageList` 实现均未使用（走 offset 分页）；新增列表接口沿用上述 offset 模式，不要引入 `lastId` 游标逻辑。

## 实体设计

- 字段命名 Java `camelCase` → MongoDB `snake_case`（用 `@Field("plan_no")`）
- 基础字段：`id / bizStatus / createTime / updateTime / creatorId / creator / updatorId / updator`
- 同一实体多层访问时，各层（mp/task/service）分别建自己的 Repository 继承各自 BaseRepository

## ❌ 常见错误

- 忘加 `biz_status` 过滤
- mp 用 `new Update()` 漏填审计字段
- 分页无 `sort()` 导致结果不稳定
- `update_time` 未设置
