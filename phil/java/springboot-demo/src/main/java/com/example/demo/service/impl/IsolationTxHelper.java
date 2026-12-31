package com.example.demo.service.impl;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Isolation;
import org.springframework.transaction.annotation.Transactional;

import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;

import static org.springframework.transaction.annotation.Isolation.READ_UNCOMMITTED;

/**
 * 每个方法都是独立的 Spring 事务单元，通过 @Transactional(isolation=...) 声明隔离级别。
 * 必须作为独立 Bean 注入，不能在同类内部 this.xxx() 调用（否则绕过 AOP 代理）。
 */
@Component
public class IsolationTxHelper {

    @Autowired
    private JdbcTemplate jdbcTemplate;

    // ─── 脏读 ─────────────────────────────────────────────────────────────────

    @Transactional(isolation = READ_UNCOMMITTED, rollbackFor = Exception.class)
    public void dirtyReadTxA(CountDownLatch txAUpdated, CountDownLatch txBDone) throws Exception {
        jdbcTemplate.update("UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
        txAUpdated.countDown();
        txBDone.await(5, TimeUnit.SECONDS);
        throw new RuntimeException("intentional rollback");
    }

    @Transactional(isolation = READ_UNCOMMITTED)
    public int dirtyReadTxB(CountDownLatch txAUpdated) throws Exception {
        txAUpdated.await(5, TimeUnit.SECONDS);
        Integer age = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        return age != null ? age : -1;
    }

    // ─── 脏读（已解决）────────────────────────────────────────────────────────

    @Transactional(isolation = Isolation.READ_COMMITTED, rollbackFor = Exception.class)
    public void noRirtyReadTxA(CountDownLatch txAUpdated, CountDownLatch txBDone) throws Exception {
        jdbcTemplate.update("UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
        txAUpdated.countDown();
        txBDone.await(5, TimeUnit.SECONDS);
        throw new RuntimeException("intentional rollback");
    }

    @Transactional(isolation = Isolation.READ_COMMITTED)
    public int noDirtyReadTxB(CountDownLatch txAUpdated) throws Exception {
        txAUpdated.await(5, TimeUnit.SECONDS);
        Integer age = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        return age != null ? age : -1;
    }

    // ─── 不可重复读 ───────────────────────────────────────────────────────────

    @Transactional(isolation = Isolation.READ_COMMITTED, rollbackFor = Exception.class)
    public int[] nonRepeatableTxA(CountDownLatch txAFirstRead, CountDownLatch txBCommitted) throws Exception {
        Integer age1 = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        int read1 = age1 != null ? age1 : -1;
        txAFirstRead.countDown();

        txBCommitted.await(5, TimeUnit.SECONDS);

        Integer age2 = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        int read2 = age2 != null ? age2 : -1;
        return new int[]{read1, read2};
    }

    @Transactional(isolation = Isolation.READ_COMMITTED)
    public void nonRepeatableTxB(CountDownLatch txAFirstRead) throws Exception {
        txAFirstRead.await(5, TimeUnit.SECONDS);
        jdbcTemplate.update("UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
    }

    // ─── 不可重复读（已解决）──────────────────────────────────────────────────

    @Transactional(isolation = Isolation.REPEATABLE_READ, rollbackFor = Exception.class)
    public int[] repeatableTxA(CountDownLatch txAFirstRead, CountDownLatch txBCommitted) throws Exception {
        Integer age1 = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        int read1 = age1 != null ? age1 : -1;
        txAFirstRead.countDown();

        txBCommitted.await(5, TimeUnit.SECONDS);

        Integer age2 = jdbcTemplate.queryForObject(
            "SELECT age FROM user WHERE username = 'iso_demo_alice'", Integer.class);
        int read2 = age2 != null ? age2 : -1;
        return new int[]{read1, read2};
    }

    @Transactional(isolation = Isolation.READ_COMMITTED)
    public void repeatableTxB(CountDownLatch txAFirstRead) throws Exception {
        txAFirstRead.await(5, TimeUnit.SECONDS);
        jdbcTemplate.update("UPDATE user SET age = 99 WHERE username = 'iso_demo_alice'");
    }

    // ─── 幻读 ─────────────────────────────────────────────────────────────────

    @Transactional(isolation = Isolation.REPEATABLE_READ, rollbackFor = Exception.class)
    public int[] phantomTxA(CountDownLatch txAFirstRead, CountDownLatch txBCommitted) throws Exception {
        Integer c1 = jdbcTemplate.queryForObject(
            "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%'", Integer.class);
        int count1 = c1 != null ? c1 : 0;
        txAFirstRead.countDown();

        txBCommitted.await(5, TimeUnit.SECONDS);

        // FOR UPDATE 是当前读，绕过 MVCC，能看到 txB 插入的幻行
        Integer c2 = jdbcTemplate.queryForObject(
            "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%' FOR UPDATE", Integer.class);
        int count2 = c2 != null ? c2 : 0;
        return new int[]{count1, count2};
    }

    @Transactional(isolation = Isolation.READ_COMMITTED)
    public void phantomTxB(CountDownLatch txAFirstRead) throws Exception {
        txAFirstRead.await(5, TimeUnit.SECONDS);
        jdbcTemplate.update(
            "INSERT INTO user(username, email, age) VALUES('iso_demo_bob', 'bob@demo.test', 25)");
    }

    // ─── 幻读（已解决）───────────────────────────────────────────────────────

    @Transactional(isolation = Isolation.SERIALIZABLE)
    public void serializableTxA(CountDownLatch txALocked, CountDownLatch txBStarted) throws Exception {
        jdbcTemplate.queryForObject(
            "SELECT COUNT(*) FROM user WHERE username LIKE 'iso_demo_%'", Integer.class);
        txALocked.countDown();
        txBStarted.await(5, TimeUnit.SECONDS);
        Thread.sleep(500);
    }

    @Transactional(isolation = Isolation.SERIALIZABLE)
    public void serializableTxB(CountDownLatch txALocked, CountDownLatch txBStarted,
                                AtomicLong txBBlockedMs) throws Exception {
        txALocked.await(5, TimeUnit.SECONDS);
        txBStarted.countDown();
        long start = System.currentTimeMillis();
        try {
            jdbcTemplate.update(
                "INSERT INTO user(username, email, age) VALUES('iso_demo_bob', 'bob@demo.test', 25)");
        } finally {
            txBBlockedMs.set(System.currentTimeMillis() - start);
        }
    }
}
