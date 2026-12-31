# 事务隔离级别生产演示 Design

## 目标

通过 HTTP 接口，用服务端自动模拟并发事务的方式，演示 MySQL 三种经典并发问题（脏读、不可重复读、幻读）及对应的隔离级别解决方案。每种现象提供成对接口：problem 展示问题，solution 展示修复。

## 方案选型

采用 **Service 层注入 DataSource，原生 JDBC + 双线程模拟并发**：
- 与现有 `LockDemoController` 风格一致
- 隔离级别控制完全透明（`SET SESSION TRANSACTION ISOLATION LEVEL`）
- 返回结构化 JSON，一次请求即可观察完整现象

## 架构

```
IsolationDemoController  (GET /isolation-demo/**)
        ↓
IsolationDemoService / IsolationDemoServiceImpl
        ↓
DataSource（原生 JDBC，两个线程 + CountDownLatch）
        ↓
DemoResult（返回给调用方）
```

## 新增文件

| 文件 | 说明 |
|------|------|
| `entity/DemoResult.java` | 演示结果结构体 |
| `service/IsolationDemoService.java` | 接口，6 个演示方法 |
| `service/impl/IsolationDemoServiceImpl.java` | 实现，原生 JDBC + 双线程 |
| `controller/IsolationDemoController.java` | 6 个 GET 接口 |

不修改任何现有文件，不新增 Maven 依赖。

## 接口列表

| Method | Path | 演示内容 |
|--------|------|---------|
| GET | `/isolation-demo/dirty-read/problem` | READ UNCOMMITTED — 脏读发生 |
| GET | `/isolation-demo/dirty-read/solution` | READ COMMITTED — 阻止脏读 |
| GET | `/isolation-demo/non-repeatable-read/problem` | READ COMMITTED — 不可重复读发生 |
| GET | `/isolation-demo/non-repeatable-read/solution` | REPEATABLE READ — 阻止不可重复读 |
| GET | `/isolation-demo/phantom-read/problem` | REPEATABLE READ + FOR UPDATE — 幻读发生 |
| GET | `/isolation-demo/phantom-read/solution` | SERIALIZABLE — 阻止幻读 |

## DemoResult 结构

```java
public class DemoResult {
    private String phenomenon;      // "脏读" / "不可重复读" / "幻读"
    private String isolationLevel;  // 使用的隔离级别
    private String txAAction;       // 事务A做了什么
    private String txBAction;       // 事务B做了什么
    private Object txBRead;         // 事务B实际读到的值（int 或 count）
    private Object expected;        // 正确/预期值
    private boolean hasProblem;     // true=问题出现，false=被隔离级别阻止
    private String explanation;     // 现象解释
}
```

返回示例（problem）：
```json
{
  "phenomenon": "脏读",
  "isolationLevel": "READ UNCOMMITTED",
  "txAAction": "将 alice 的 age 改为 99，未提交，最终回滚",
  "txBAction": "在 txA 未提交时读取 alice 的 age",
  "txBRead": 99,
  "expected": 20,
  "hasProblem": true,
  "explanation": "txB 读到了 txA 未提交的脏数据 99，但 txA 已回滚，实际值仍为 20"
}
```

返回示例（solution）：
```json
{
  "phenomenon": "脏读（已解决）",
  "isolationLevel": "READ COMMITTED",
  "txAAction": "将 alice 的 age 改为 99，未提交，最终回滚",
  "txBAction": "在 txA 未提交时读取 alice 的 age",
  "txBRead": 20,
  "expected": 20,
  "hasProblem": false,
  "explanation": "READ COMMITTED 阻止了脏读，txB 读到的是已提交的值 20"
}
```

## 数据管理

- 每次请求开始时插入临时行：`username=iso_demo_alice, age=20`
- 请求结束后在 `finally` 块中执行 `DELETE WHERE username LIKE 'iso_demo_%'`
- 幻读演示中 txB 插入的 `iso_demo_bob` 也在此清理范围内

## 线程协调

与测试代码相同模式：CountDownLatch 精确控制两个事务的交叉时序。异常通过 `AtomicReference<Exception>` 传回主线程，统一包装为 `RuntimeException` 抛出（由 `GlobalExceptionHandler` 转为 400 响应）。

## 幻读说明

MySQL REPEATABLE READ 下普通 SELECT 通过 MVCC 防止幻读。problem 接口用"先快照读，再 FOR UPDATE 当前读"来触发幻读，与测试代码逻辑一致。solution 接口用 SERIALIZABLE，SELECT 自动加间隙锁阻止 txB 插入。

## 成功标准

- 6 个接口均可正常响应
- problem 接口的 `hasProblem: true`，solution 接口的 `hasProblem: false`
- 每次请求后数据库无残留测试数据
- `mvn test` 全项目测试不回归
