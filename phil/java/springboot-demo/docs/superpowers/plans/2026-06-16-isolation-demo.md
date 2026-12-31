# 事务隔离级别生产演示 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增 6 个 REST 接口（`/isolation-demo/**`），服务端自动模拟并发事务，演示 MySQL 3 种隔离级别问题及解决方案，返回结构化 JSON 描述现象。

**Architecture:** 遵循 `LockDemoController` 模式，新增 Controller → Service → ServiceImpl。Service 使用 Spring Boot 的 `TransactionTemplate`（设置隔离级别）+ `JdbcTemplate`（执行 SQL），双线程 + `CountDownLatch` 模拟并发事务交叉时序，返回 `DemoResult`。

**Tech Stack:** Spring Boot 3, `TransactionTemplate`, `JdbcTemplate`, `PlatformTransactionManager`, JUnit 5 + `@WebMvcTest`

---

## 文件变动

| 操作 | 文件 |
|------|------|
| 新增 | `src/main/java/com/example/demo/entity/DemoResult.java` |
| 新增 | `src/main/java/com/example/demo/service/IsolationDemoService.java` |
| 新增 | `src/main/java/com/example/demo/service/impl/IsolationDemoServiceImpl.java` |
| 新增 | `src/main/java/com/example/demo/controller/IsolationDemoController.java` |
| 新增 | `src/test/java/com/example/demo/controller/IsolationDemoControllerTest.java` |

---

## Task 1: DemoResult 实体

**Files:**
- Create: `src/main/java/com/example/demo/entity/DemoResult.java`

- [ ] **Step 1: 创建 DemoResult 类**

```java
package com.example.demo.entity;

public class DemoResult {
    private String phenomenon;
    private String isolationLevel;
    private String txAAction;
    private String txBAction;
    private Object txBRead;
    private Object expected;
    private boolean hasProblem;
    private String explanation;

    public DemoResult(String phenomenon, String isolationLevel,
                      String txAAction, String txBAction,
                      Object txBRead, Object expected,
                      boolean hasProblem, String explanation) {
        this.phenomenon = phenomenon;
        this.isolationLevel = isolationLevel;
        this.txAAction = txAAction;
        this.txBAction = txBAction;
        this.txBRead = txBRead;
        this.expected = expected;
        this.hasProblem = hasProblem;
        this.explanation = explanation;
    }

    public String getPhenomenon()     { return phenomenon; }
    public String getIsolationLevel() { return isolationLevel; }
    public String getTxAAction()      { return txAAction; }
    public String getTxBAction()      { return txBAction; }
    public Object getTxBRead()        { return txBRead; }
    public Object getExpected()       { return expected; }
    public boolean isHasProblem()     { return hasProblem; }
    public String getExplanation()    { return explanation; }
}
```

- [ ] **Step 2: 验证编译**

```bash
mvn compile -q
```

预期：BUILD SUCCESS

---

## Task 2: Service 接口 + Controller（TDD：先写测试）

**Files:**
- Create: `src/main/java/com/example/demo/service/IsolationDemoService.java`
- Create: `src/main/java/com/example/demo/controller/IsolationDemoController.java`
- Create: `src/test/java/com/example/demo/controller/IsolationDemoControllerTest.java`

- [ ] **Step 1: 创建 Service 接口**

```java
package com.example.demo.service;

import com.example.demo.entity.DemoResult;

public interface IsolationDemoService {
    DemoResult dirtyReadProblem();
    DemoResult dirtyReadSolution();
    DemoResult nonRepeatableReadProblem();
    DemoResult nonRepeatableReadSolution();
    DemoResult phantomReadProblem();
    DemoResult phantomReadSolution();
}
```

- [ ] **Step 2: 先写 Controller 测试（TDD）**

```java
package com.example.demo.controller;

import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

@WebMvcTest(IsolationDemoController.class)
class IsolationDemoControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private IsolationDemoService isolationDemoService;

    private DemoResult mockResult(boolean hasProblem) {
        return new DemoResult("脏读", "READ UNCOMMITTED",
                "txA action", "txB action", 99, 20, hasProblem, "explanation");
    }

    @Test
    void dirtyReadProblem_returns200WithHasProblemTrue() throws Exception {
        when(isolationDemoService.dirtyReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/isolation-demo/dirty-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.hasProblem").value(true));
    }

    @Test
    void dirtyReadSolution_returns200WithHasProblemFalse() throws Exception {
        when(isolationDemoService.dirtyReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/isolation-demo/dirty-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.hasProblem").value(false));
    }

    @Test
    void nonRepeatableReadProblem_returns200() throws Exception {
        when(isolationDemoService.nonRepeatableReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/isolation-demo/non-repeatable-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void nonRepeatableReadSolution_returns200() throws Exception {
        when(isolationDemoService.nonRepeatableReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/isolation-demo/non-repeatable-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void phantomReadProblem_returns200() throws Exception {
        when(isolationDemoService.phantomReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/isolation-demo/phantom-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void phantomReadSolution_returns200() throws Exception {
        when(isolationDemoService.phantomReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/isolation-demo/phantom-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
```

- [ ] **Step 3: 运行测试，确认编译失败（Controller 不存在）**

```bash
mvn test -Dtest=IsolationDemoControllerTest 2>&1 | tail -5
```

预期：编译失败，`IsolationDemoController` 找不到

- [ ] **Step 4: 创建 Controller**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/isolation-demo")
public class IsolationDemoController {

    @Autowired
    private IsolationDemoService isolationDemoService;

    @GetMapping("/dirty-read/problem")
    public Result<DemoResult> dirtyReadProblem() {
        return Result.success(isolationDemoService.dirtyReadProblem());
    }

    @GetMapping("/dirty-read/solution")
    public Result<DemoResult> dirtyReadSolution() {
        return Result.success(isolationDemoService.dirtyReadSolution());
    }

    @GetMapping("/non-repeatable-read/problem")
    public Result<DemoResult> nonRepeatableReadProblem() {
        return Result.success(isolationDemoService.nonRepeatableReadProblem());
    }

    @GetMapping("/non-repeatable-read/solution")
    public Result<DemoResult> nonRepeatableReadSolution() {
        return Result.success(isolationDemoService.nonRepeatableReadSolution());
    }

    @GetMapping("/phantom-read/problem")
    public Result<DemoResult> phantomReadProblem() {
        return Result.success(isolationDemoService.phantomReadProblem());
    }

    @GetMapping("/phantom-read/solution")
    public Result<DemoResult> phantomReadSolution() {
        return Result.success(isolationDemoService.phantomReadSolution());
    }
}
```

- [ ] **Step 5: 运行 Controller 测试，确认通过**

```bash
mvn test -Dtest=IsolationDemoControllerTest
```

预期：`Tests run: 6, Failures: 0, Errors: 0`

---

## Task 3: ServiceImpl 骨架

**Files:**
- Create: `src/main/java/com/example/demo/service/impl/IsolationDemoServiceImpl.java`

**说明：** 使用 Spring Boot 的 `TransactionTemplate` 设置隔离级别，`JdbcTemplate` 执行 SQL。`TransactionTemplate.execute()` 内的整个 lambda 运行在同一事务中，lambda 结束时自动提交；`status.setRollbackOnly()` 标记回滚。由于 Spring 事务绑定到线程，两个线程各自持有独立事务，互不干扰。

- [ ] **Step 1: 创建 ServiceImpl 骨架**

```java
package com.example.demo.service.impl;

import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Service;
import org.springframework.transaction.PlatformTransactionManager;
import org.springframework.transaction.TransactionDefinition;
import org.springframework.transaction.support.TransactionTemplate;

import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;
import java.util.concurrent.atomic.AtomicReference;

@Service
public class IsolationDemoServiceImpl implements IsolationDemoService {

    @Autowired
    private PlatformTransactionManager transactionManager;

    @Autowired
    private JdbcTemplate jdbcTemplate;

    /** 创建指定隔离级别的 TransactionTemplate，每次调用返回新实例（线程安全）。 */
    private TransactionTemplate txTemplate(int isolationLevel) {
        TransactionTemplate t = new TransactionTemplate(transactionManager);
        t.setIsolationLevel(isolationLevel);
        return t;
    }

    private void setUp() {
        jdbcTemplate.update("DELETE FROM user WHERE username LIKE 'iso_demo_%'");
        jdbcTemplate.update(
            "INSERT INTO user(username, email, age) VALUES('iso_demo_alice', 'alice@demo.test', 20)");
    }

    private void tearDown() {
        try {
            jdbcTemplate.update("DELETE FROM user WHERE username LIKE 'iso_demo_%'");
        } catch (Exception ignored) {}
    }

    private void checkError(AtomicReference<Exception> error) {
        if (error.get() != null) {
            throw new RuntimeException("演示执行失败", error.get());
        }
    }

    @Override
    public DemoResult dirtyReadProblem() {
        throw new UnsupportedOperationException("未实现");
    }

    @Override
    public DemoResult dirtyReadSolution() {
        throw new UnsupportedOperationException("未实现");
    }

    @Override
    public DemoResult nonRepeatableReadProblem() {
        throw new UnsupportedOperationException("未实现");
    }

    @Override
    public DemoResult nonRepeatableReadSolution() {
        throw new UnsupportedOperationException("未实现");
    }

    @Override
    public DemoResult phantomReadProblem() {
        throw new UnsupportedOperationException("未实现");
    }

    @Override
    public DemoResult phantomReadSolution() {
        throw new UnsupportedOperationException("未实现");
    }
}
```

- [ ] **Step 2: 验证编译**

```bash
mvn compile -q
```

预期：BUILD SUCCESS

- [ ] **Step 3: 运行测试确认无回归**

```bash
mvn test -Dtest=IsolationDemoControllerTest,UserControllerTest,UserServiceTest,LockDemoServiceTest
```

预期：`Tests run: 22, Failures: 0, Errors: 0`

---

## Task 4: 脏读演示（problem + solution）

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/IsolationDemoServiceImpl.java`

**现象：**
- problem：txA 用 `READ_UNCOMMITTED` 更新 age=99 未提交，txB 用 `READ_UNCOMMITTED` 读到 99，txA 回滚
- solution：同样场景，txB 改用 `READ_COMMITTED`，读到原始值 20

- [ ] **Step 1: 实现 dirtyReadProblem() — 替换 `throw new UnsupportedOperationException("未实现")`**

```java
@Override
public DemoResult dirtyReadProblem() {
    try {
        setUp();
        AtomicInteger txBRead = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBDone    = new CountDownLatch(1);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_READ_UNCOMMITTED).execute(status -> {
                try {
                    jdbcTemplate.update(
                        "UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
                    txAUpdated.countDown();
                    txBDone.await(5, TimeUnit.SECONDS);
                    status.setRollbackOnly(); // 标记回滚
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            try {
                txTemplate(TransactionDefinition.ISOLATION_READ_UNCOMMITTED).execute(status -> {
                    try {
                        txAUpdated.await(5, TimeUnit.SECONDS);
                        Integer age = jdbcTemplate.queryForObject(
                            "SELECT age FROM user WHERE username = 'iso_demo_alice'",
                            Integer.class);
                        txBRead.set(age != null ? age : -1);
                    } catch (Exception e) {
                        error.set(e);
                    }
                    return null;
                });
            } finally {
                txBDone.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);
        checkError(error);

        return new DemoResult(
            "脏读",
            "READ UNCOMMITTED",
            "将 alice 的 age 改为 99，未提交，最终回滚",
            "在 txA 未提交期间读取 alice 的 age",
            txBRead.get(),
            20,
            txBRead.get() != 20,
            "txB 读到了 txA 未提交的值 " + txBRead.get() + "，txA 回滚后实际值仍为 20，这是脏数据"
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 2: 实现 dirtyReadSolution() — 替换 `throw new UnsupportedOperationException("未实现")`**

```java
@Override
public DemoResult dirtyReadSolution() {
    try {
        setUp();
        AtomicInteger txBRead = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBDone    = new CountDownLatch(1);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                try {
                    jdbcTemplate.update(
                        "UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
                    txAUpdated.countDown();
                    txBDone.await(5, TimeUnit.SECONDS);
                    status.setRollbackOnly();
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            try {
                txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                    try {
                        txAUpdated.await(5, TimeUnit.SECONDS);
                        Integer age = jdbcTemplate.queryForObject(
                            "SELECT age FROM user WHERE username = 'iso_demo_alice'",
                            Integer.class);
                        txBRead.set(age != null ? age : -1);
                    } catch (Exception e) {
                        error.set(e);
                    }
                    return null;
                });
            } finally {
                txBDone.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);
        checkError(error);

        return new DemoResult(
            "脏读（已解决）",
            "READ COMMITTED",
            "将 alice 的 age 改为 99，未提交，最终回滚",
            "在 txA 未提交期间读取 alice 的 age",
            txBRead.get(),
            20,
            txBRead.get() != 20,
            "READ COMMITTED 阻止了脏读，txB 只能读到已提交的值 " + txBRead.get()
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 3: 启动应用，测试两个接口**

```bash
# 终端1
mvn spring-boot:run

# 终端2
curl -s http://localhost:8080/isolation-demo/dirty-read/problem | python3 -m json.tool
curl -s http://localhost:8080/isolation-demo/dirty-read/solution | python3 -m json.tool
```

预期 problem：`"hasProblem": true, "txBRead": 99`

预期 solution：`"hasProblem": false, "txBRead": 20`

---

## Task 5: 不可重复读演示（problem + solution）

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/IsolationDemoServiceImpl.java`

**现象：**
- problem：txA 在 `READ_COMMITTED` 下读两次，中间 txB 更新并提交，两次读结果不同
- solution：txA 改用 `REPEATABLE_READ`，MVCC 快照保证两次读一致

- [ ] **Step 1: 实现 nonRepeatableReadProblem()**

```java
@Override
public DemoResult nonRepeatableReadProblem() {
    try {
        setUp();
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                try {
                    Integer age1 = jdbcTemplate.queryForObject(
                        "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
                    read1.set(age1 != null ? age1 : -1);
                    txAFirstRead.countDown();

                    txBCommitted.await(5, TimeUnit.SECONDS);

                    Integer age2 = jdbcTemplate.queryForObject(
                        "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
                    read2.set(age2 != null ? age2 : -1);
                    status.setRollbackOnly();
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            try {
                txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                    try {
                        txAFirstRead.await(5, TimeUnit.SECONDS);
                        jdbcTemplate.update(
                            "UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
                        // lambda 正常返回 → Spring 自动提交
                    } catch (Exception e) {
                        error.set(e);
                        status.setRollbackOnly();
                    }
                    return null;
                });
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);
        checkError(error);

        return new DemoResult(
            "不可重复读",
            "READ COMMITTED",
            "在 txA 两次读取之间，将 alice 的 age 改为 99 并提交",
            "在同一事务中两次读取 alice 的 age",
            read1.get() + " → " + read2.get(),
            "20 → 20",
            read1.get() != read2.get(),
            "txA 两次读到不同的值（" + read1.get() + " → " + read2.get() +
            "），READ COMMITTED 每次读都看到最新已提交数据"
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 2: 实现 nonRepeatableReadSolution()**

```java
@Override
public DemoResult nonRepeatableReadSolution() {
    try {
        setUp();
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_REPEATABLE_READ).execute(status -> {
                try {
                    Integer age1 = jdbcTemplate.queryForObject(
                        "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
                    read1.set(age1 != null ? age1 : -1);
                    txAFirstRead.countDown();

                    txBCommitted.await(5, TimeUnit.SECONDS);

                    Integer age2 = jdbcTemplate.queryForObject(
                        "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
                    read2.set(age2 != null ? age2 : -1);
                    status.setRollbackOnly();
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            try {
                txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                    try {
                        txAFirstRead.await(5, TimeUnit.SECONDS);
                        jdbcTemplate.update(
                            "UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
                    } catch (Exception e) {
                        error.set(e);
                        status.setRollbackOnly();
                    }
                    return null;
                });
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);
        checkError(error);

        return new DemoResult(
            "不可重复读（已解决）",
            "REPEATABLE READ",
            "在 txA 两次读取之间，将 alice 的 age 改为 99 并提交",
            "在同一事务中两次读取 alice 的 age",
            read1.get() + " → " + read2.get(),
            "20 → 20",
            read1.get() != read2.get(),
            "REPEATABLE READ 通过 MVCC 快照保证两次读一致，txA 始终读到 " + read1.get()
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 3: 测试两个接口**

```bash
curl -s http://localhost:8080/isolation-demo/non-repeatable-read/problem | python3 -m json.tool
curl -s http://localhost:8080/isolation-demo/non-repeatable-read/solution | python3 -m json.tool
```

预期 problem：`"txBRead": "20 → 99"`, `"hasProblem": true`

预期 solution：`"txBRead": "20 → 20"`, `"hasProblem": false`

---

## Task 6: 幻读演示（problem + solution）

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/IsolationDemoServiceImpl.java`

**现象：**
- problem：txA 在 `REPEATABLE_READ` 下先快照读（COUNT=1），txB 插入并提交，txA 再用 `FOR UPDATE` 当前读（COUNT=2）
- solution：txA 用 `SERIALIZABLE`，SELECT 自动加间隙锁，txB 的 INSERT 被阻塞约 500ms

**注意：** `FOR UPDATE` 是 MySQL 原生语法，必须通过 `jdbcTemplate.queryForObject()` 直接执行，Spring 不提供对应的抽象封装。

- [ ] **Step 1: 实现 phantomReadProblem()**

```java
@Override
public DemoResult phantomReadProblem() {
    try {
        setUp();
        AtomicInteger count1 = new AtomicInteger(-1);
        AtomicInteger count2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_REPEATABLE_READ).execute(status -> {
                try {
                    // 第一次：MVCC 快照读，不加锁
                    Integer c1 = jdbcTemplate.queryForObject(
                        "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%'",
                        Integer.class);
                    count1.set(c1 != null ? c1 : 0);
                    txAFirstRead.countDown();

                    txBCommitted.await(5, TimeUnit.SECONDS);

                    // 第二次：FOR UPDATE 当前读，绕过 MVCC，能看到 txB 插入的新行
                    Integer c2 = jdbcTemplate.queryForObject(
                        "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%' FOR UPDATE",
                        Integer.class);
                    count2.set(c2 != null ? c2 : 0);
                    status.setRollbackOnly();
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            try {
                txTemplate(TransactionDefinition.ISOLATION_READ_COMMITTED).execute(status -> {
                    try {
                        txAFirstRead.await(5, TimeUnit.SECONDS);
                        jdbcTemplate.update(
                            "INSERT INTO user(username, email, age) " +
                            "VALUES('iso_demo_bob', 'bob@demo.test', 25)");
                    } catch (Exception e) {
                        error.set(e);
                        status.setRollbackOnly();
                    }
                    return null;
                });
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);
        checkError(error);

        return new DemoResult(
            "幻读",
            "REPEATABLE READ + FOR UPDATE",
            "插入新用户 iso_demo_bob 并提交",
            "两次查询 iso_demo_% 的总行数（第二次用 FOR UPDATE）",
            count1.get() + " → " + count2.get(),
            "1 → 1",
            count1.get() != count2.get(),
            "第一次快照读为 " + count1.get() + " 行，FOR UPDATE 当前读绕过 MVCC 看到 " +
            count2.get() + " 行，多出的是幻行"
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 2: 实现 phantomReadSolution()**

```java
@Override
public DemoResult phantomReadSolution() {
    try {
        setUp();
        CountDownLatch txALocked  = new CountDownLatch(1);
        CountDownLatch txBStarted = new CountDownLatch(1);
        AtomicLong txBBlockedMs   = new AtomicLong(0);
        AtomicReference<Exception> error = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_SERIALIZABLE).execute(status -> {
                try {
                    // SERIALIZABLE 下 SELECT 自动加 S 锁 + 间隙锁
                    jdbcTemplate.queryForObject(
                        "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%'",
                        Integer.class);
                    txALocked.countDown();
                    txBStarted.await(5, TimeUnit.SECONDS);
                    Thread.sleep(500); // 持锁 500ms，确保 txB 被阻塞
                    // lambda 正常返回 → Spring 自动提交，释放锁
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        Thread txB = new Thread(() -> {
            txTemplate(TransactionDefinition.ISOLATION_SERIALIZABLE).execute(status -> {
                try {
                    txALocked.await(5, TimeUnit.SECONDS);
                    txBStarted.countDown();
                    long start = System.currentTimeMillis();
                    try {
                        jdbcTemplate.update(
                            "INSERT INTO user(username, email, age) " +
                            "VALUES('iso_demo_bob', 'bob@demo.test', 25)");
                    } finally {
                        txBBlockedMs.set(System.currentTimeMillis() - start);
                    }
                } catch (Exception e) {
                    error.set(e);
                    status.setRollbackOnly();
                }
                return null;
            });
        });

        txA.start(); txB.start();
        txA.join(7000); txB.join(7000);
        checkError(error);

        return new DemoResult(
            "幻读（已解决）",
            "SERIALIZABLE",
            "尝试插入新用户 iso_demo_bob，被间隙锁阻塞 " + txBBlockedMs.get() + "ms",
            "查询 iso_demo_% 总行数（SERIALIZABLE 自动加间隙锁）",
            "txB 阻塞等待 " + txBBlockedMs.get() + "ms",
            "txB 被阻塞直到 txA 提交",
            false,
            "SERIALIZABLE 下 SELECT 自动加间隙锁，txB 的 INSERT 等待了 " +
            txBBlockedMs.get() + "ms，幻读被阻止"
        );
    } catch (RuntimeException e) {
        throw e;
    } catch (Exception e) {
        throw new RuntimeException("演示执行失败", e);
    } finally {
        tearDown();
    }
}
```

- [ ] **Step 3: 测试两个接口**

```bash
curl -s http://localhost:8080/isolation-demo/phantom-read/problem | python3 -m json.tool
curl -s http://localhost:8080/isolation-demo/phantom-read/solution | python3 -m json.tool
```

预期 problem：`"txBRead": "1 → 2"`, `"hasProblem": true`

预期 solution：`"txBRead": "txB 阻塞等待 5XXms"`, `"hasProblem": false`

---

## Task 7: 全量验证

- [ ] **Step 1: 运行全项目单元测试**

```bash
mvn test
```

预期：`Tests run: 28, Failures: 0, Errors: 0`（原 22 个 + 新增 6 个 Controller 测试）

- [ ] **Step 2: 确认无残留数据**

```bash
mysql -u root -pPhil@1123 springboot_demo -e "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%';"
```

预期：`0`

- [ ] **Step 3: 测试全部 6 个接口**

```bash
for path in \
  "dirty-read/problem" \
  "dirty-read/solution" \
  "non-repeatable-read/problem" \
  "non-repeatable-read/solution" \
  "phantom-read/problem" \
  "phantom-read/solution"
do
  echo "=== $path ==="
  curl -s "http://localhost:8080/isolation-demo/$path" | python3 -m json.tool | grep -E "hasProblem|txBRead|phenomenon|isolationLevel"
  echo
done
```

预期：problem 接口 `hasProblem: true`，solution 接口 `hasProblem: false`，全部返回 `code: 200`
