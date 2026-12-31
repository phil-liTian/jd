# 事务隔离级别集成测试 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增 `IsolationLevelTest`，用双线程 + 原生 JDBC 对 MySQL 4 种隔离级别的 6 个并发现象（允许/阻止各若干）做集成验证。

**Architecture:** 每个测试获取两条原生 JDBC 连接，通过 `SET SESSION TRANSACTION ISOLATION LEVEL` 控制隔离级别，`CountDownLatch` 精确编排两事务交叉时序，主线程最后断言结果。`@BeforeEach` 插入基础数据，`@AfterEach` 按前缀清理，测试间完全隔离。

**Tech Stack:** Spring Boot 3 (`@SpringBootTest`), JUnit 5, `javax.sql.DataSource`, 原生 JDBC, MySQL 8 InnoDB

---

## 文件变动

| 操作 | 文件 |
|------|------|
| 新增 | `src/test/java/com/example/demo/service/IsolationLevelTest.java` |

不修改任何现有文件，不新增 M 依赖。

---

## Task 1: 测试类骨架（setUp / tearDown / 辅助方法）

**Files:**
- Create: `src/test/java/com/example/demo/service/IsolationLevelTest.java`

- [ ] **Step 1: 创建测试类骨架**

```java
package com.example.demo.service;

import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import javax.sql.DataSource;
import java.sql.*;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest
class IsolationLevelTest {

    @Autowired
    private DataSource dataSource;

    @BeforeEach
    void setUp() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM user WHERE username LIKE 'iso_test_%'");
            stmt.execute("INSERT INTO user(username, email, age) VALUES('iso_test_alice', 'alice@iso.test', 20)");
        }
    }

    @AfterEach
    void tearDown() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM user WHERE username LIKE 'iso_test_%'");
        }
    }

    /**
     * 获取一条手动事务连接，并设置 Session 隔离级别。
     * 调用方负责 commit/rollback 和 close。
     */
    private Connection openConnection(String isolationLevel) throws SQLException {
        Connection conn = dataSource.getConnection();
        conn.setAutoCommit(false);
        try (Statement stmt = conn.createStatement()) {
            stmt.execute("SET SESSION TRANSACTION ISOLATION LEVEL " + isolationLevel);
        }
        return conn;
    }
}
```

- [ ] **Step 2: 验证骨架编译通过**

```bash
mvn compile -Dtest=IsolationLevelTest -q
```

预期：BUILD SUCCESS，无编译错误。

- [ ] **Step 3: 运行空测试类**

```bash
mvn test -Dtest=IsolationLevelTest
```

预期：`Tests run: 0`，BUILD SUCCESS。

---

## Task 2: READ UNCOMMITTED — 允许脏读

**Files:**
- Modify: `src/test/java/com/example/demo/service/IsolationLevelTest.java`

**现象说明：** 事务 A 修改一行但未提交，事务 B 在 `READ UNCOMMITTED` 下能读到该未提交的值（脏读）。A 最终 rollback，B 读到的数据是"脏"的。

- [ ] **Step 1: 在类中添加测试方法**

在 `IsolationLevelTest` 最后一个 `}` 之前添加：

```java
    @Test
    void readUncommitted_dirtyRead_allowed() throws Exception {
        AtomicInteger dirtyValue = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBRead    = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A：修改 age=99，但不提交
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("READ UNCOMMITTED")) {
                conn.createStatement().executeUpdate(
                    "UPDATE user SET age = 99 WHERE username = 'iso_test_alice'"
                );
                txAUpdated.countDown();                // 通知 B 可以读
                txBRead.await(5, TimeUnit.SECONDS);    // 等 B 读完
                conn.rollback();                       // 回滚，脏数据消失
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：在 A 未提交时读取
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("READ UNCOMMITTED")) {
                txAUpdated.await(5, TimeUnit.SECONDS);
                ResultSet rs = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs.next()) dirtyValue.set(rs.getInt("age"));
                txBRead.countDown();
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertEquals(99, dirtyValue.get(), "READ UNCOMMITTED 应能读到 A 未提交的修改（脏读）");
    }
```

- [ ] **Step 2: 运行测试，确认通过**

```bash
mvn test -Dtest="IsolationLevelTest#readUncommitted_dirtyRead_allowed"
```

预期：`Tests run: 1, Failures: 0, Errors: 0`

---

## Task 3: READ COMMITTED — 阻止脏读 + 允许不可重复读

**Files:**
- Modify: `src/test/java/com/example/demo/service/IsolationLevelTest.java`

- [ ] **Step 1: 添加"阻止脏读"测试**

在类末尾 `}` 前添加：

```java
    @Test
    void readCommitted_dirtyRead_prevented() throws Exception {
        AtomicInteger value = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBRead    = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A：修改 age=99，不提交
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("READ COMMITTED")) {
                conn.createStatement().executeUpdate(
                    "UPDATE user SET age = 99 WHERE username = 'iso_test_alice'"
                );
                txAUpdated.countDown();
                txBRead.await(5, TimeUnit.SECONDS);
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：应读到原始值 20，而非 A 的未提交值
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("READ COMMITTED")) {
                txAUpdated.await(5, TimeUnit.SECONDS);
                ResultSet rs = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs.next()) value.set(rs.getInt("age"));
                txBRead.countDown();
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertEquals(20, value.get(), "READ COMMITTED 应阻止脏读，B 应读到原始值 20");
    }
```

- [ ] **Step 2: 添加"允许不可重复读"测试**

在类末尾 `}` 前继续添加：

```java
    @Test
    void readCommitted_nonRepeatableRead_allowed() throws Exception {
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead  = new CountDownLatch(1);
        CountDownLatch txBCommitted  = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A（读者）：在同一事务中读两次
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("READ COMMITTED")) {
                ResultSet rs1 = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs1.next()) read1.set(rs1.getInt("age"));
                txAFirstRead.countDown();              // 通知 B 可以修改

                txBCommitted.await(5, TimeUnit.SECONDS); // 等 B 提交

                ResultSet rs2 = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs2.next()) read2.set(rs2.getInt("age"));
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：修改并提交
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("READ COMMITTED")) {
                txAFirstRead.await(5, TimeUnit.SECONDS);
                conn.createStatement().executeUpdate(
                    "UPDATE user SET age = 99 WHERE username = 'iso_test_alice'"
                );
                conn.commit();
                txBCommitted.countDown();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertEquals(20, read1.get(), "第一次读应为 20");
        assertEquals(99, read2.get(), "READ COMMITTED 下两次读应不同（不可重复读）");
    }
```

- [ ] **Step 3: 运行两个 READ COMMITTED 测试**

```bash
mvn test -Dtest="IsolationLevelTest#readCommitted_dirtyRead_prevented+readCommitted_nonRepeatableRead_allowed"
```

预期：`Tests run: 2, Failures: 0, Errors: 0`

---

## Task 4: REPEATABLE READ — 阻止不可重复读 + 允许幻读

**Files:**
- Modify: `src/test/java/com/example/demo/service/IsolationLevelTest.java`

**幻读说明（重要）：** MySQL InnoDB 在 REPEATABLE READ 下，**普通 SELECT** 走 MVCC 快照，实际上也防了幻读。要触发幻读，必须用 `SELECT ... FOR UPDATE`（当前读/locking read），它绕过 MVCC 直接读最新数据，能看到其他事务已提交的新行。

- [ ] **Step 1: 添加"阻止不可重复读"测试**

```java
    @Test
    void repeatableRead_nonRepeatableRead_prevented() throws Exception {
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A（读者）：两次读同一行
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("REPEATABLE READ")) {
                ResultSet rs1 = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs1.next()) read1.set(rs1.getInt("age"));
                txAFirstRead.countDown();

                txBCommitted.await(5, TimeUnit.SECONDS);

                ResultSet rs2 = conn.createStatement().executeQuery(
                    "SELECT age FROM user WHERE username = 'iso_test_alice'"
                );
                if (rs2.next()) read2.set(rs2.getInt("age"));
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：修改并提交
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("REPEATABLE READ")) {
                txAFirstRead.await(5, TimeUnit.SECONDS);
                conn.createStatement().executeUpdate(
                    "UPDATE user SET age = 99 WHERE username = 'iso_test_alice'"
                );
                conn.commit();
                txBCommitted.countDown();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertEquals(20, read1.get(), "第一次读应为 20");
        assertEquals(20, read2.get(), "REPEATABLE READ 下两次读应相同（防止不可重复读）");
    }
```

- [ ] **Step 2: 添加"允许幻读"测试**

```java
    @Test
    void repeatableRead_phantomRead_allowed() throws Exception {
        AtomicInteger count1 = new AtomicInteger(-1);
        AtomicInteger count2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A（读者）：先快照读，再当前读
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("REPEATABLE READ")) {
                // 第一次：MVCC 快照读（不加锁），只看到 alice
                ResultSet rs1 = conn.createStatement().executeQuery(
                    "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%'"
                );
                if (rs1.next()) count1.set(rs1.getInt(1));
                txAFirstRead.countDown();

                txBCommitted.await(5, TimeUnit.SECONDS);

                // 第二次：FOR UPDATE 当前读，绕过 MVCC，能看到 B 插入的 bob（幻读）
                ResultSet rs2 = conn.createStatement().executeQuery(
                    "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%' FOR UPDATE"
                );
                if (rs2.next()) count2.set(rs2.getInt(1));
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：插入新行并提交
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("REPEATABLE READ")) {
                txAFirstRead.await(5, TimeUnit.SECONDS);
                conn.createStatement().executeUpdate(
                    "INSERT INTO user(username, email, age) VALUES('iso_test_bob', 'bob@iso.test', 25)"
                );
                conn.commit();
                txBCommitted.countDown();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertEquals(1, count1.get(), "第一次快照读应只有 alice（1 行）");
        assertEquals(2, count2.get(), "REPEATABLE READ + FOR UPDATE 应看到幻读（alice + bob = 2 行）");
    }
```

- [ ] **Step 3: 运行两个 REPEATABLE READ 测试**

```bash
mvn test -Dtest="IsolationLevelTest#repeatableRead_nonRepeatableRead_prevented+repeatableRead_phantomRead_allowed"
```

预期：`Tests run: 2, Failures: 0, Errors: 0`

---

## Task 5: SERIALIZABLE — 阻止幻读

**Files:**
- Modify: `src/test/java/com/example/demo/service/IsolationLevelTest.java`

**验证方式：** SERIALIZABLE 下，普通 SELECT 自动升级为加共享锁 + 间隙锁（next-key lock）。事务 A 持锁期间，事务 B 的 INSERT 被阻塞。通过记录 B 实际等待时长（> 300ms）来断言阻塞确实发生。事务 A 持锁 500ms 后提交，B 才能完成插入。

- [ ] **Step 1: 添加"阻止幻读"测试**

```java
    @Test
    void serializable_phantomRead_prevented() throws Exception {
        CountDownLatch txALocked  = new CountDownLatch(1);
        CountDownLatch txBStarted = new CountDownLatch(1);
        AtomicLong txBBlockedMs   = new AtomicLong(0);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A：SELECT 加共享锁 + 间隙锁，持锁 500ms 后提交
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection("SERIALIZABLE")) {
                // SERIALIZABLE 下普通 SELECT 自动加 S 锁 + next-key lock
                conn.createStatement().executeQuery(
                    "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%'"
                );
                txALocked.countDown();                  // A 已持锁
                txBStarted.await(5, TimeUnit.SECONDS);  // 等 B 启动后再保持锁
                Thread.sleep(500);                      // 持锁 500ms
                conn.commit();                          // 释放锁
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：INSERT 应被 A 的间隙锁阻塞，直到 A 提交
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection("SERIALIZABLE")) {
                txALocked.await(5, TimeUnit.SECONDS);
                txBStarted.countDown();
                long start = System.currentTimeMillis();
                conn.createStatement().executeUpdate(
                    "INSERT INTO user(username, email, age) VALUES('iso_test_bob', 'bob@iso.test', 25)"
                );
                txBBlockedMs.set(System.currentTimeMillis() - start);
                conn.commit();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(7000); txB.join(7000);

        assertNull(threadError.get(), "线程异常: " + threadError.get());
        assertTrue(txBBlockedMs.get() > 300,
            "SERIALIZABLE 应阻塞 B 的 INSERT > 300ms，实际等待: " + txBBlockedMs.get() + "ms");
    }
```

- [ ] **Step 2: 运行 SERIALIZABLE 测试**

```bash
mvn test -Dtest="IsolationLevelTest#serializable_phantomRead_prevented"
```

预期：`Tests run: 1, Failures: 0, Errors: 0`

---

## Task 6: 全量验证

- [ ] **Step 1: 运行全部 6 个测试**

```bash
mvn test -Dtest=IsolationLevelTest
```

预期输出：
```
Tests run: 6, Failures: 0, Errors: 0, Skipped: 0
```

- [ ] **Step 2: 确认无残留数据**

```bash
mysql -u root -pPhil@1123 springboot_demo -e "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%';"
```

预期：`0`

- [ ] **Step 3: 运行全项目测试，确认无回归**

```bash
mvn test
```

预期：全部通过，`BUILD SUCCESS`
