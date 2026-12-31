# 事务隔离级别集成测试设计

## 目标

用双线程 + 原生 JDBC 连接，对 MySQL 4 种隔离级别的经典并发现象（脏读、不可重复读、幻读）进行可见的集成测试验证：每个级别演示它「允许」的现象，也验证它「阻止」的现象。

## 方案选型

采用 **双线程 + 原生 JDBC + 显式隔离级别设置**：

- 通过 `SET SESSION TRANSACTION ISOLATION LEVEL X` 直接控制每条连接的隔离级别
- `CountDownLatch` 精确编排两个事务的交叉时序
- 不依赖 Spring 事务抽象，隔离行为完全透明，适合作为学习材料

排除方案：
- `TransactionTemplate`：隐藏底层细节，教学价值低
- Testcontainers：引入额外依赖，项目已有真实 MySQL，无必要

## 架构

### 文件

```
src/test/java/com/example/demo/service/
└── IsolationLevelTest.java   （新增，约 200 行）
```

不修改任何现有文件，不新增 Maven 依赖。

### 测试类结构

```
IsolationLevelTest  @SpringBootTest
│
├── @Autowired DataSource
├── @BeforeEach  插入基础行：username=iso_test_alice, email, age=20
├── @AfterEach   DELETE FROM user WHERE username LIKE 'iso_test_%'
│
├── READ UNCOMMITTED
│   ├── dirtyRead_allowed         事务A写未提交 → 事务B读到脏数据 → 断言读到
│   └── （无需额外"防止"测试，下一级覆盖）
│
├── READ COMMITTED
│   ├── dirtyRead_prevented       事务A写未提交 → 事务B读不到 → 断言读不到
│   └── nonRepeatableRead_allowed 事务A读两次，中间事务B修改提交 → 断言两次不同
│
├── REPEATABLE READ（MySQL 默认）
│   ├── nonRepeatableRead_prevented 事务A读两次，中间事务B修改提交 → 断言两次相同
│   └── phantomRead_allowed         事务A用 SELECT FOR UPDATE 读两次，中间事务B插入提交 → 断言行数不同
│
└── SERIALIZABLE
    └── phantomRead_prevented       事务A持有范围锁 → 事务B的 INSERT 被阻塞直到A提交
```

### 并发时序编排

每个测试用 3 个 `CountDownLatch` 节点：

```
线程A: 开始事务 → 操作1 → signal(latch1) → await(latch2) → 操作2 → signal(latch3)
线程B:                      await(latch1) → 操作   → signal(latch2)
主线程:                                                              await(latch3) → 断言
```

### 关键实现细节

**隔离级别设置**：对每条原生连接执行：
```sql
SET SESSION TRANSACTION ISOLATION LEVEL READ UNCOMMITTED  -- 或其他级别
SET autocommit = 0
```

**MySQL InnoDB 幻读说明**：REPEATABLE READ 下，普通 `SELECT` 通过 MVCC 快照读实际上也防了幻读。要触发幻读必须用 `SELECT ... FOR UPDATE`（当前读/locking read）。测试中注释此差异。

**连接清理**：两个线程的连接在 `finally` 块中 `rollback()` + `close()`，确保不污染后续测试。

**超时保护**：`CountDownLatch.await(5, TimeUnit.SECONDS)` 防止死锁导致测试永久挂起，超时后断言失败并打印原因。

**SERIALIZABLE 阻塞测试**：事务B的 INSERT 在事务A未提交时会阻塞，通过记录等待时长（> 100ms）来断言阻塞确实发生，而非靠异常。

## 测试用例清单

| 测试方法 | 隔离级别 | 验证现象 | 期望结果 |
|---------|---------|---------|---------|
| `readUncommitted_dirtyRead_allowed` | READ UNCOMMITTED | 脏读 | 读到未提交数据 |
| `readCommitted_dirtyRead_prevented` | READ COMMITTED | 脏读被阻止 | 读不到未提交数据 |
| `readCommitted_nonRepeatableRead_allowed` | READ COMMITTED | 不可重复读 | 两次读结果不同 |
| `repeatableRead_nonRepeatableRead_prevented` | REPEATABLE READ | 不可重复读被阻止 | 两次读结果相同 |
| `repeatableRead_phantomRead_allowed` | REPEATABLE READ | 幻读（FOR UPDATE） | 两次 FOR UPDATE 行数不同 |
| `serializable_phantomRead_prevented` | SERIALIZABLE | 幻读被阻止 | 事务B插入被阻塞 |

## 成功标准

- 6 个测试方法全部通过
- 每个测试独立运行不互相影响
- `@AfterEach` 后 `user` 表中无 `iso_test_` 前缀数据残留
- 不引入新依赖，`mvn test -Dtest=IsolationLevelTest` 直接可运行
