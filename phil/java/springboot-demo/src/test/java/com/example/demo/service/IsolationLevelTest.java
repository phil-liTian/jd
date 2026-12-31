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
    private Connection openConnection(int isolationLevel) throws SQLException {
        Connection conn = dataSource.getConnection();
        conn.setAutoCommit(false);
        conn.setTransactionIsolation(isolationLevel);
        return conn;
    }

    @Test
    void readUncommitted_dirtyRead_allowed() throws Exception {
        AtomicInteger dirtyValue = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBRead    = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A：修改 age=99，但不提交
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_UNCOMMITTED)) {
                try (Statement stmt = conn.createStatement()) {
                    stmt.executeUpdate("UPDATE user SET age = 99 WHERE username = 'iso_test_alice'");
                }
                txAUpdated.countDown();                // 通知 B 可以读
                assertTrue(txBRead.await(5, TimeUnit.SECONDS), "txB 未能在超时前完成读取");
                conn.rollback();                       // 回滚，脏数据消失
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：在 A 未提交时读取
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_UNCOMMITTED)) {
                assertTrue(txAUpdated.await(5, TimeUnit.SECONDS), "txA 未能在超时前完成更新");
                try (Statement stmt = conn.createStatement();
                     ResultSet rs = stmt.executeQuery(
                         "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                    if (rs.next()) dirtyValue.set(rs.getInt("age"));
                }
                txBRead.countDown();
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertEquals(99, dirtyValue.get(), "READ UNCOMMITTED 应能读到 A 未提交的修改（脏读）");
    }

    @Test
    void readCommitted_dirtyRead_prevented() throws Exception {
        AtomicInteger value = new AtomicInteger(-1);
        CountDownLatch txAUpdated = new CountDownLatch(1);
        CountDownLatch txBRead    = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_COMMITTED)) {
                try (Statement stmt = conn.createStatement()) {
                    stmt.executeUpdate("UPDATE user SET age = 99 WHERE username = 'iso_test_alice'");
                }
                txAUpdated.countDown();
                assertTrue(txBRead.await(5, TimeUnit.SECONDS), "txB 未能在超时前完成读取");
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_COMMITTED)) {
                assertTrue(txAUpdated.await(5, TimeUnit.SECONDS), "txA 未能在超时前完成更新");
                try (Statement stmt = conn.createStatement();
                     ResultSet rs = stmt.executeQuery(
                         "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                    if (rs.next()) value.set(rs.getInt("age"));
                }
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            } finally {
                txBRead.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertEquals(20, value.get(), "READ COMMITTED 应阻止脏读，B 应读到原始值 20");
    }

    @Test
    void readCommitted_nonRepeatableRead_allowed() throws Exception {
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_COMMITTED)) {
                try (Statement stmt = conn.createStatement();
                     ResultSet rs = stmt.executeQuery(
                         "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                    if (rs.next()) read1.set(rs.getInt("age"));
                }
                txAFirstRead.countDown();
                assertTrue(txBCommitted.await(5, TimeUnit.SECONDS), "txB 未能在超时前提交");
                try (Statement stmt = conn.createStatement();
                     ResultSet rs = stmt.executeQuery(
                         "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                    if (rs.next()) read2.set(rs.getInt("age"));
                }
                conn.rollback();
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_COMMITTED)) {
                assertTrue(txAFirstRead.await(5, TimeUnit.SECONDS), "txA 未能在超时前完成第一次读");
                try (Statement stmt = conn.createStatement()) {
                    stmt.executeUpdate("UPDATE user SET age = 99 WHERE username = 'iso_test_alice'");
                }
                conn.commit();
            } catch (Exception e) {
                threadError.set(e);
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertEquals(20, read1.get(), "第一次读应为 20");
        assertEquals(99, read2.get(), "READ COMMITTED 下两次读应不同（不可重复读）");
    }

    @Test
    void repeatableRead_nonRepeatableRead_prevented() throws Exception {
        AtomicInteger read1 = new AtomicInteger(-1);
        AtomicInteger read2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_REPEATABLE_READ)) {
                try {
                    try (Statement stmt = conn.createStatement();
                         ResultSet rs = stmt.executeQuery(
                             "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                        if (rs.next()) read1.set(rs.getInt("age"));
                    }
                    txAFirstRead.countDown();
                    assertTrue(txBCommitted.await(5, TimeUnit.SECONDS), "txB 未能在超时前提交");
                    try (Statement stmt = conn.createStatement();
                         ResultSet rs = stmt.executeQuery(
                             "SELECT age FROM user WHERE username = 'iso_test_alice'")) {
                        if (rs.next()) read2.set(rs.getInt("age"));
                    }
                } finally {
                    conn.rollback();
                }
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_READ_COMMITTED)) {
                assertTrue(txAFirstRead.await(5, TimeUnit.SECONDS), "txA 未能在超时前完成第一次读");
                try (Statement stmt = conn.createStatement()) {
                    stmt.executeUpdate("UPDATE user SET age = 99 WHERE username = 'iso_test_alice'");
                }
                conn.commit();
            } catch (Exception e) {
                threadError.set(e);
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertEquals(20, read1.get(), "第一次读应为 20");
        assertEquals(20, read2.get(), "REPEATABLE READ 下两次读应相同（防止不可重复读）");
    }

    @Test
    void repeatableRead_phantomRead_allowed() throws Exception {
        AtomicInteger count1 = new AtomicInteger(-1);
        AtomicInteger count2 = new AtomicInteger(-1);
        CountDownLatch txAFirstRead = new CountDownLatch(1);
        CountDownLatch txBCommitted = new CountDownLatch(1);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_REPEATABLE_READ)) {
                try {
                    // 第一次：MVCC 快照读，不加锁，只看到 alice
                    try (Statement stmt = conn.createStatement();
                         ResultSet rs = stmt.executeQuery(
                             "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%'")) {
                        if (rs.next()) count1.set(rs.getInt(1));
                    }
                    txAFirstRead.countDown();
                    assertTrue(txBCommitted.await(5, TimeUnit.SECONDS), "txB 未能在超时前提交");
                    // 第二次：FOR UPDATE 当前读，绕过 MVCC，能看到 B 插入的 bob（幻读）
                    try (Statement stmt = conn.createStatement();
                         ResultSet rs = stmt.executeQuery(
                             "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%' FOR UPDATE")) {
                        if (rs.next()) count2.set(rs.getInt(1));
                    }
                } finally {
                    conn.rollback();
                }
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_REPEATABLE_READ)) {
                assertTrue(txAFirstRead.await(5, TimeUnit.SECONDS), "txA 未能在超时前完成第一次读");
                try (Statement stmt = conn.createStatement()) {
                    stmt.executeUpdate(
                        "INSERT INTO user(username, email, age) VALUES('iso_test_bob', 'bob@iso.test', 25)"
                    );
                }
                conn.commit();
            } catch (Exception e) {
                threadError.set(e);
            } finally {
                txBCommitted.countDown();
            }
        });

        txA.start(); txB.start();
        txA.join(6000); txB.join(6000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertEquals(1, count1.get(), "第一次快照读应只有 alice（1 行）");
        assertEquals(2, count2.get(), "REPEATABLE READ + FOR UPDATE 应看到幻读（alice + bob = 2 行）");
    }

    @Test
    void serializable_phantomRead_prevented() throws Exception {
        CountDownLatch txALocked  = new CountDownLatch(1);
        CountDownLatch txBStarted = new CountDownLatch(1);
        AtomicLong txBBlockedMs   = new AtomicLong(0);
        AtomicReference<Exception> threadError = new AtomicReference<>();

        // 事务 A：SELECT 自动加 S 锁 + 间隙锁，持锁 500ms 后提交
        Thread txA = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_SERIALIZABLE)) {
                try {
                    // SERIALIZABLE 下普通 SELECT 自动加 S 锁 + next-key lock
                    try (Statement stmt = conn.createStatement();
                         ResultSet rs = stmt.executeQuery(
                             "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_test_%'")) {
                        rs.next(); // 触发加锁
                    }
                    txALocked.countDown();                  // A 已持锁
                    assertTrue(txBStarted.await(5, TimeUnit.SECONDS), "txB 未能在超时前启动");
                    Thread.sleep(500);                      // 持锁 500ms，确保 B 被阻塞
                    conn.commit();                          // 释放锁
                } catch (Exception e) {
                    conn.rollback();
                    throw e;
                }
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        // 事务 B：INSERT 应被 A 的间隙锁阻塞，直到 A 提交
        Thread txB = new Thread(() -> {
            try (Connection conn = openConnection(Connection.TRANSACTION_SERIALIZABLE)) {
                assertTrue(txALocked.await(5, TimeUnit.SECONDS), "txA 未能在超时前获取锁");
                txBStarted.countDown();
                long start = System.currentTimeMillis();
                try {
                    try (Statement stmt = conn.createStatement()) {
                        stmt.executeUpdate(
                            "INSERT INTO user(username, email, age) VALUES('iso_test_bob', 'bob@iso.test', 25)"
                        );
                    }
                    conn.commit();
                } catch (Exception e) {
                    conn.rollback();
                    throw e;
                } finally {
                    txBBlockedMs.set(System.currentTimeMillis() - start);
                }
            } catch (Exception e) {
                threadError.set(e);
            }
        });

        txA.start(); txB.start();
        txA.join(7000); txB.join(7000);

        assertFalse(txA.isAlive(), "txA 未在预期时间内结束");
        assertFalse(txB.isAlive(), "txB 未在预期时间内结束");
        assertNull(threadError.get(), () -> "线程异常: " + threadError.get().getMessage());
        assertTrue(txBBlockedMs.get() > 300,
            "SERIALIZABLE 应阻塞 B 的 INSERT > 300ms，实际等待: " + txBBlockedMs.get() + "ms");
    }
}
