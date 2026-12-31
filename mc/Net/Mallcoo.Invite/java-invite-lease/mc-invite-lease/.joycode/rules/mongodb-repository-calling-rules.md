# MongoDB Repository 调用规范规则

## 规则概述
本规则定义了在使用 Spring Data MongoDB 时，Repository 方法的正确调用规范和实现模式。

## 核心规则

### 1. 禁止使用 Repository() 包装方法
**问题描述**: Repository 实例本身就是目标类型，不需要调用 `.Repository()` 方法。

**错误示例**:
```java
leaseOrderRepo.Repository().GetAsync(criteria);
```

**正确示例**:
```java
leaseOrderRepo.GetAsync(criteria);
```

### 2. GetAsync 和 FindOneAndUpdateAsync 参数类型
**问题描述**: 这些方法接受 `Criteria` 对象，不需要用 `Query.query()` 包装。

**错误示例**:
```java
leaseOrderRepo.GetAsync(Query.query(Criteria.where("OrderNo").is(orderNo)));
leaseOrderRepo.FindOneAndUpdateAsync(Query.query(criteria), update);
```

**正确示例**:
```java
leaseOrderRepo.GetAsync(Criteria.where("OrderNo").is(orderNo));
leaseOrderRepo.FindOneAndUpdateAsync(criteria, update);
```

### 3. UpdateOneAsync 方法参数
**问题描述**: `UpdateOneAsync` 方法接受 `(Criteria, Update)` 参数，不是实体对象。

**错误示例**:
```java
leaseOrderRepo.UpdateOneAsync(criteria, order); // 传入整个实体对象
```

**正确示例**:
```java
leaseOrderRepo.UpdateOneAsync(
    Criteria.where("OrderNo").is(orderNo),
    new Update()
        .set("Status", order.getStatus())
        .set("UpdateTime", order.getUpdateTime())
        .set("Logs", order.getLogs())
);
```

## Repository 方法实现模式

### GetListAsync 方法标准实现
**用途**: 根据条件查询实体列表

**实现模板**:
```java
/**
 * 根据条件获取实体列表
 * 对应 C# 代码：GetListAsync
 *
 * @param criteria 查询条件
 * @return 实体列表
 */
public List<EntityType> GetListAsync(Criteria criteria) {
    Query query = new Query(criteria);
    return getMongoTemplate().find(query, EntityType.class);
}
```

**应用场景**: 
- 订单周期任务中查询待处理订单列表
- 库存提醒任务中查询低库存物品列表
- 批量处理业务场景

## 类型转换注意事项

### LocalDateTime 时间计算
**问题描述**: `LocalDateTime` 的时间减法方法需要 `long` 类型参数。

**错误示例**:
```java
// 如果 config.getDeliveryDeadline() 返回 double 类型
LocalDateTime tagTime = LocalDateTime.now().minusHours(config.getDeliveryDeadline()); // 编译错误
```

**正确示例**:
```java
LocalDateTime tagTime = LocalDateTime.now().minusHours((long) config.getDeliveryDeadline());
```

## 常见问题排查清单

在遇到 MongoDB Repository 调用错误时，按以下顺序检查：

1. [ ] 是否使用了 `.Repository()` 包装？如果有，移除它
2. [ ] `GetAsync` 和 `FindOneAndUpdateAsync` 是否直接传入 `Criteria`？如果是 `Query` 对象，改为 `Criteria`
3. [ ] `UpdateOneAsync` 是否传入 `Update` 对象？如果传入实体对象，改为 `Update` 对象
4. [ ] 时间计算是否使用了正确的类型转换？`double` → `long`
5. [ ] Repository 中是否实现了需要的 `GetListAsync` 方法？如果没有，添加标准实现

## 方法签名速查表

| 方法名 | 参数类型 | 返回类型 | 说明 |
|--------|----------|----------|------|
| `GetAsync` | `Criteria` | `Entity` | 查询单个实体 |
| `GetAsync` | `Long` | `Entity` | 根据 ID 查询单个实体 |
| `GetListAsync` | `Criteria` | `List<Entity>` | 查询实体列表 |
| `FindOneAndUpdateAsync` | `Criteria, Update` | `Entity` | 查找并更新单个实体 |
| `UpdateOneAsync` | `Criteria, Update` | `void` | 更新单个实体 |
| `InsertAsync` | `Entity` | `void` | 插入实体 |

## 最佳实践

1. **一致性**: 在所有 Repository 中保持方法命名和签名一致
2. **文档化**: 每个方法都添加 JavaDoc 注释，说明对应的 C# 代码
3. **类型安全**: 使用明确的类型转换，避免编译错误
4. **批量操作**: 对于批量查询场景，优先使用 `GetListAsync` 而不是循环单个查询

## 相关文件示例

- `LeaseConfigRepository.java` - 配置仓储实现
- `LeaseOrderRepository.java` - 订单仓储实现
- `LeaseItemInfoRepository.java` - 物品仓储实现