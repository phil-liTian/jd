# 缓存与数据库双写一致性演示设计（Cache-Aside）

**日期**：2026-06-17  
**状态**：已审核

## 目标

在 Spring Boot + MyBatis + MySQL + Redis 项目中，演示 Cache-Aside 模式下「写操作顺序」对缓存一致性的影响：

- **Bad**：先更新缓存，再写 DB → DB 失败时缓存已污染（脏数据）
- **Good**：先写 DB，再删缓存 → DB 失败时缓存不受影响（读 miss 后从 DB 加载真实值）

## 新增文件

```
controller/CacheConsistencyDemoController.java
service/CacheConsistencyDemoService.java
service/impl/CacheConsistencyDemoServiceImpl.java
```

**不新增表、不新增依赖**，复用已有 `Product` 实体、`ProductMapper` 和 Redis 配置。

## Redis Key 规范

| Key | 说明 | TTL |
|-----|------|-----|
| `demo:cs:{id}` | Cache-Aside 缓存，存 Product JSON | 60s |

前缀 `demo:cs:` 与现有 `demo:pen:`、`demo:bd:`、`demo:ava:` 保持一致。

## 接口设计

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/cache-consistency/product?id={id}` | Cache-Aside 读取（两个写版本共用） |
| PUT | `/api/cache-consistency/bad?id={id}&stock={stock}&failDb={true/false}` | Bad：先写缓存 → 再写 DB |
| PUT | `/api/cache-consistency/good?id={id}&stock={stock}&failDb={true/false}` | Good：先写 DB → 再删缓存 |
| DELETE | `/api/cache-consistency/cache?id={id}` | 手动清除缓存，重置演示状态 |

## 核心逻辑

### 读操作（共用）

```
getProduct(id):
  1. 查 Redis（demo:cs:{id}）→ 命中则返回
  2. Miss → 查 DB → 写入缓存（TTL 60s）→ 返回
```

### Bad 版本：先写缓存，再写 DB

```
updateBad(id, stock, failDb):
  1. 将新 stock 更新到 Redis（demo:cs:{id}）
  2. 若 failDb=true → 抛异常，流程终止
  3. 写 DB（productMapper.updateStock）
```

**结果**：DB 写失败时缓存已被污染，后续读取返回脏数据。

### Good 版本：先写 DB，再删缓存

```
updateGood(id, stock, failDb):
  1. 若 failDb=true → 抛异常，流程终止（DB 未写，缓存未动）
  2. 写 DB（productMapper.updateStock）
  3. 删除 Redis key（demo:cs:{id}）
```

**结果**：DB 写失败时缓存不受影响，下次读取 miss → 从 DB 加载真实值。

## 演示步骤

```
# 步骤 1：预热缓存（读一次，让缓存有值）
GET /api/cache-consistency/product?id=1

# 步骤 2：触发 Bad 场景 —— DB 失败但缓存已更新
PUT /api/cache-consistency/bad?id=1&stock=999&failDb=true
# 预期：接口返回错误

# 步骤 3：再次读取，观察脏数据
GET /api/cache-consistency/product?id=1
# 预期：stock=999（脏数据，DB 实际未变）

# 步骤 4：清除缓存，重置状态
DELETE /api/cache-consistency/cache?id=1

# 步骤 5：触发 Good 场景 —— DB 失败，缓存不受影响
PUT /api/cache-consistency/good?id=1&stock=999&failDb=true
# 预期：接口返回错误

# 步骤 6：再次读取，观察一致性
GET /api/cache-consistency/product?id=1
# 预期：返回 DB 真实值（stock 未变），缓存未污染
```

## 不在范围内

- Write-Through、延迟双删等其他一致性策略（可作为后续扩展）
- 并发场景下的 ABA 问题
- 分布式锁保护写操作
