package com.example.demo.service;

import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import javax.sql.DataSource;
import java.math.BigDecimal;
import java.sql.*;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest
class PessimisticLockTest {

    @Autowired
    private DataSource dataSource;

    @BeforeEach
    void setUp() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM transfer_record WHERE from_id IN (100, 101)");
            stmt.execute("DELETE FROM account WHERE id IN (100, 101)");
            stmt.execute("INSERT INTO account(id, name, balance) VALUES(100, 'Alice', 1000.00)");
            stmt.execute("INSERT INTO account(id, name, balance) VALUES(101, 'Bob',   1000.00)");
        }
    }

    @AfterEach
    void tearDown() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM transfer_record WHERE from_id IN (100, 101)");
            stmt.execute("DELETE FROM account WHERE id IN (100, 101)");
        }
    }

    private Connection openTx() throws SQLException {
        Connection conn = dataSource.getConnection();
        conn.setAutoCommit(false);
        return conn;
    }

    /**
     * 正确加锁顺序：两个事务都先锁 id=100，再锁 id=101。
     * T1(100→101) 和 T2(101→100) 并发时，T2 在第一步就等 T1 释放 id=100，
     * 不持有任何锁，不形成循环等待，所以两笔转账都能成功。
     */
    @Test
    void transferSafe_concurrentOppositeDirections_bothSucceed() throws Exception {
        AtomicBoolean t1Success = new AtomicBoolean(false);
        AtomicBoolean t2Success = new AtomicBoolean(false);
        AtomicReference<Exception> error = new AtomicReference<>();

        CountDownLatch t1LockedFirst  = new CountDownLatch(1);
        CountDownLatch t2Started      = new CountDownLatch(1);

        // T1：100 → 101，锁住 id=100 后等 T2 启动，再继续锁 id=101
        Thread t1 = new Thread(() -> {
            try (Connection conn = openTx()) {
                try {
                    // 按升序加锁：先锁 id=100
                    lockAccount(conn, 100);
                    t1LockedFirst.countDown();
                    assertTrue(t2Started.await(5, TimeUnit.SECONDS));
                    Thread.sleep(200); // 给 T2 时间去争抢 id=100（会被阻塞）

                    // 再锁 id=101
                    lockAccount(conn, 101);
                    transfer(conn, 100, 101, new BigDecimal("50"));
                    conn.commit();
                    t1Success.set(true);
                } catch (Exception e) {
                    conn.rollback();
                    error.set(e);
                }
            } catch (Exception e) {
                error.set(e);
            }
        });

        // T2：101 → 100，正确实现同样先锁 id=100（升序），被 T1 阻塞，T1 提交后顺序执行
        Thread t2 = new Thread(() -> {
            try (Connection conn = openTx()) {
                try {
                    assertTrue(t1LockedFirst.await(5, TimeUnit.SECONDS));
                    t2Started.countDown();
                    // 升序：先锁 id=100（T1 持有，阻塞等待）
                    lockAccount(conn, 100);
                    lockAccount(conn, 101);
                    transfer(conn, 101, 100, new BigDecimal("30"));
                    conn.commit();
                    t2Success.set(true);
                } catch (Exception e) {
                    conn.rollback();
                    error.set(e);
                }
            } catch (Exception e) {
                error.set(e);
            }
        });

        t1.start(); t2.start();
        t1.join(10000); t2.join(10000);

        assertNull(error.get(), () -> "意外异常: " + error.get().getMessage());
        assertTrue(t1Success.get(), "T1 应成功");
        assertTrue(t2Success.get(), "T2 应成功");

        // 验证最终余额：Alice 1000-50+30=980，Bob 1000+50-30=1020
        assertBalance(100, new BigDecimal("980.00"));
        assertBalance(101, new BigDecimal("1020.00"));
    }

    /**
     * 错误加锁顺序：T1 先锁 id=100 再锁 id=101，T2 先锁 id=101 再锁 id=100。
     * 两个事务各持一把锁并等待对方持有的锁，形成循环等待。
     * MySQL 死锁检测触发后回滚其中一个事务，被回滚方抛出异常。
     */
    @Test
    void transferDeadlock_concurrentOppositeDirections_oneRollsBack() throws InterruptedException {
        AtomicBoolean t1Success = new AtomicBoolean(false);
        AtomicBoolean t2Success = new AtomicBoolean(false);
        AtomicBoolean deadlockDetected = new AtomicBoolean(false);

        CountDownLatch t1LockedFirst = new CountDownLatch(1);
        CountDownLatch t2LockedFirst = new CountDownLatch(1);

        // T1：按 100→101 顺序加锁
        Thread t1 = new Thread(() -> {
            try (Connection conn = openTx()) {
                try {
                    lockAccount(conn, 100);      // T1 持有 id=100
                    t1LockedFirst.countDown();
                    assertTrue(t2LockedFirst.await(5, TimeUnit.SECONDS));
                    // 此时 T2 持有 id=101，T1 等待 id=101 → 循环等待
                    lockAccount(conn, 101);
                    transfer(conn, 100, 101, new BigDecimal("50"));
                    conn.commit();
                    t1Success.set(true);
                } catch (SQLException e) {
                    conn.rollback();
                    if (e.getMessage() != null && e.getMessage().contains("Deadlock")) {
                        deadlockDetected.set(true);
                    }
                } catch (Exception e) {
                    conn.rollback();
                }
            } catch (Exception ignored) {}
        });

        // T2：按 101→100 顺序加锁（与 T1 相反）
        Thread t2 = new Thread(() -> {
            try (Connection conn = openTx()) {
                try {
                    assertTrue(t1LockedFirst.await(5, TimeUnit.SECONDS));
                    lockAccount(conn, 101);      // T2 持有 id=101
                    t2LockedFirst.countDown();
                    // 此时 T1 持有 id=100，T2 等待 id=100 → 循环等待
                    lockAccount(conn, 100);
                    transfer(conn, 101, 100, new BigDecimal("30"));
                    conn.commit();
                    t2Success.set(true);
                } catch (SQLException e) {
                    conn.rollback();
                    if (e.getMessage() != null && e.getMessage().contains("Deadlock")) {
                        deadlockDetected.set(true);
                    }
                } catch (Exception e) {
                    conn.rollback();
                }
            } catch (Exception ignored) {}
        });

        t1.start(); t2.start();
        t1.join(10000); t2.join(10000);

        assertTrue(deadlockDetected.get(), "应检测到 MySQL 死锁异常");
        // 恰好一个成功，一个被回滚
        assertTrue(t1Success.get() ^ t2Success.get(), "死锁应导致恰好一个事务被回滚");
    }

    // ---- 工具方法 ----

    private void lockAccount(Connection conn, long id) throws SQLException {
        try (PreparedStatement ps = conn.prepareStatement(
                "SELECT id, balance FROM account WHERE id = ? FOR UPDATE")) {
            ps.setLong(1, id);
            ps.executeQuery();
        }
    }

    private void transfer(Connection conn, long fromId, long toId, BigDecimal amount) throws SQLException {
        BigDecimal fromBalance = getBalance(conn, fromId);
        if (fromBalance.compareTo(amount) < 0) {
            throw new RuntimeException("余额不足");
        }
        try (PreparedStatement ps = conn.prepareStatement(
                "UPDATE account SET balance = balance - ? WHERE id = ?")) {
            ps.setBigDecimal(1, amount);
            ps.setLong(2, fromId);
            ps.executeUpdate();
        }
        try (PreparedStatement ps = conn.prepareStatement(
                "UPDATE account SET balance = balance + ? WHERE id = ?")) {
            ps.setBigDecimal(1, amount);
            ps.setLong(2, toId);
            ps.executeUpdate();
        }
    }

    private BigDecimal getBalance(Connection conn, long id) throws SQLException {
        try (PreparedStatement ps = conn.prepareStatement(
                "SELECT balance FROM account WHERE id = ?")) {
            ps.setLong(1, id);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) return rs.getBigDecimal("balance");
                throw new RuntimeException("账户不存在: " + id);
            }
        }
    }

    private void assertBalance(long id, BigDecimal expected) throws Exception {
        try (Connection conn = dataSource.getConnection();
             PreparedStatement ps = conn.prepareStatement(
                     "SELECT balance FROM account WHERE id = ?")) {
            ps.setLong(1, id);
            try (ResultSet rs = ps.executeQuery()) {
                assertTrue(rs.next());
                assertEquals(0, expected.compareTo(rs.getBigDecimal("balance")),
                        "账户 " + id + " 余额应为 " + expected);
            }
        }
    }
}
