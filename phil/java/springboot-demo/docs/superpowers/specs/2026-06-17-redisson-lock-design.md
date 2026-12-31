# Redisson 分布式锁 & 看门狗 示例设计

**日期**：2026-06-17  
**目标**：通过同一个库存扣减场景，对比演示"无锁超卖 → JVM 锁单机有效 → Redisson 分布式锁多节点有效"，并直观展示看门狗自动续期行为。

---

## 1. 架构 & 组件

### 新增文件

```
controller/RedissonLockDemoController.java
service/RedissonLockDemoService.java
service/impl/RedissonLockDemoServiceImpl.java
test/java/.../service/RedissonLockDemoServiceTest.java
```

不改动任何现有文件。

### 依赖变更

`pom.xml` 中将 `spring-boot-starter-data-redis` 替换为 `redisson-spring-boot-starter`（Redisson starter 已内置 Redis 连接，不需要两者并存）。

### Service 方法

| 方法 | 锁机制 | 预期结果 |
|---|---|---|
| `deductNoLock(Long id, int qty)` | 无锁 | 并发时超卖，最终 stock < 0 |
| `deductJvmLock(Long id, int qty)` | ReentrantLock | 单机并发准确；多实例场景失效 |
| `deductRedissonLock(Long id, int qty)` | RLock（看门狗自动模式） | 分布式并发准确，业务内 sleep 2s 模拟耗时 |

返回值统一为 `int`（扣减后剩余库存）。

### Controller 接口

| HTTP 方法 | 路径 | 参数 |
|---|---|---|
| POST | `/redisson/deduct-no-lock` | `?id=&qty=` |
| POST | `/redisson/deduct-jvm-lock` | `?id=&qty=` |
| POST | `/redisson/deduct-redisson-lock` | `?id=&qty=` |

统一返回 `Result<Integer>`（剩余库存）。

---

## 2. 看门狗行为 & 数据流

### 看门狗原理

1. `rLock.lock()`（不传 leaseTime）→ Redisson 默认 TTL = 30s，后台启动 WatchdogTask
2. WatchdogTask 每 **10s**（TTL/3）检测锁是否仍被当前线程持有，若是则重置 TTL 为 30s
3. `rLock.unlock()` 后 WatchdogTask 取消，锁立即释放

### `deductRedissonLock` 执行流

```
POST /redisson/deduct-redisson-lock?id=1&qty=1
    ↓
RedissonLockDemoServiceImpl
    ↓  rLock.lock()         ← 看门狗启动，TTL = 30s
    ↓  SELECT stock FROM product WHERE id = ?
    ↓  Thread.sleep(2000)   ← 模拟耗时业务
    ↓  UPDATE product SET stock = stock - qty WHERE id = ?
    ↓  rLock.unlock()       ← 看门狗取消，锁释放
    ↓
返回 Result<Integer>（剩余 stock）
```

锁的 Redis Key 格式：`redisson_stock_lock:{id}`

### 超卖日志观察

三个方法均在扣减前后各打一行日志（含线程名、扣减前 stock、扣减后 stock）。`deductNoLock` 并发时会出现"多个线程读到同一 stock 值"，`deductRedissonLock` 不会。

---

## 3. 错误处理

| 场景 | 处理方式 |
|---|---|
| 库存不足（stock < qty） | 抛 `RuntimeException("库存不足")`，由 `GlobalExceptionHandler` 统一返回 code 400 |
| Redisson 连接失败 | 不额外 catch，让异常冒泡，和项目其他 Redis 操作保持一致 |
| 锁等待 | `lock.lock()` 阻塞等待，不设 tryLock 超时（保持语义清晰） |

---

## 4. 测试策略

使用 `@SpringBootTest` 集成测试，需真实 Redis 连接（不 mock Redisson）。

| 测试方法 | 并发数 | 验证点 |
|---|---|---|
| `testNoLockOversell` | 10 线程 | 最终 stock < 0（超卖必现） |
| `testJvmLockCorrect` | 10 线程 | 最终 stock = 初始值 - 10 |
| `testRedissonLockCorrect` | 10 线程 | 最终 stock = 初始值 - 10 |

每个测试开始前通过 `ProductMapper` 将指定商品 stock 重置为 100，测试结束后断言最终值。

**不写 mock 单元测试**：分布式锁的核心是 Redis 交互行为，mock 掉 Redisson 没有教学价值。

---

## 5. 复用现有资源

- **`Product` 实体 & `ProductMapper`**：直接复用，无需新建表或 Mapper
- **`Result<T>`**：统一响应包装
- **`GlobalExceptionHandler`**：统一异常处理
- **`application.yml`**：Redis 连接配置已存在，Redisson starter 自动读取
