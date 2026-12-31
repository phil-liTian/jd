package com.example.demo.service.impl;

import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.CountDownLatch;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;
import java.util.concurrent.atomic.AtomicReference;

@Service
public class IsolationDemoServiceImpl implements IsolationDemoService {

    @Autowired
    private JdbcTemplate jdbcTemplate;

    /** 必须注入独立 Bean，不能用 this，否则 @Transactional 的 AOP 代理不生效。 */
    @Autowired
    private IsolationTxHelper tx;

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
        try {
            setUp();
            AtomicInteger txBRead = new AtomicInteger(-1);
            CountDownLatch txAUpdated = new CountDownLatch(1);
            CountDownLatch txBDone    = new CountDownLatch(1);
            AtomicReference<Exception> error = new AtomicReference<>();

            Thread txA = new Thread(() -> {
                try {
                    tx.dirtyReadTxA(txAUpdated, txBDone);
                } catch (Exception e) {
                    // intentional rollback 正常，其他才记录
                    if (!"intentional rollback".equals(e.getMessage())) {
                        error.set(e);
                    }
                }
            });

            Thread txB = new Thread(() -> {
                try {
                  txBRead.set(tx.dirtyReadTxB(txAUpdated));
                } catch (Exception e) {
                    error.set(e);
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

    @Override
    public DemoResult dirtyReadSolution() {
        try {
            setUp();
            AtomicInteger txBRead = new AtomicInteger(-1);
            CountDownLatch txAUpdated = new CountDownLatch(1);
            CountDownLatch txBDone    = new CountDownLatch(1);
            AtomicReference<Exception> error = new AtomicReference<>();

            Thread txA = new Thread(() -> {
                try {
                    tx.noRirtyReadTxA(txAUpdated, txBDone);
                } catch (Exception e) {
                    if (!"intentional rollback".equals(e.getMessage())) {
                        error.set(e);
                    }
                }
            });

            Thread txB = new Thread(() -> {
                try {
                    txBRead.set(tx.noDirtyReadTxB(txAUpdated));
                } catch (Exception e) {
                    error.set(e);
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

    @Override
    public DemoResult nonRepeatableReadProblem() {
        try {
            setUp();
            int[] reads = {-1, -1};
            CountDownLatch txAFirstRead = new CountDownLatch(1);
            CountDownLatch txBCommitted = new CountDownLatch(1);
            AtomicReference<Exception> errorA = new AtomicReference<>();
            AtomicReference<int[]> readsRef   = new AtomicReference<>(reads);

            Thread txA = new Thread(() -> {
                try {
                    readsRef.set(tx.nonRepeatableTxA(txAFirstRead, txBCommitted));
                } catch (Exception e) {
                    errorA.set(e);
                }
            });

            Thread txB = new Thread(() -> {
                try {
                    tx.nonRepeatableTxB(txAFirstRead);
                } catch (Exception e) {
                    errorA.set(e);
                } finally {
                    txBCommitted.countDown();
                }
            });

            txA.start(); txB.start();
            txA.join(6000); txB.join(6000);
            checkError(errorA);

            int read1 = readsRef.get()[0], read2 = readsRef.get()[1];
            return new DemoResult(
                "不可重复读",
                "READ COMMITTED",
                "在 txA 两次读取之间，将 alice 的 age 改为 99 并提交",
                "在同一事务中两次读取 alice 的 age",
                read1 + " → " + read2,
                "20 → 20",
                read1 != read2,
                "txA 两次读到不同的值（" + read1 + " → " + read2 +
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

    @Override
    public DemoResult nonRepeatableReadSolution() {
        try {
            setUp();
            CountDownLatch txAFirstRead = new CountDownLatch(1);
            CountDownLatch txBCommitted = new CountDownLatch(1);
            AtomicReference<Exception> error   = new AtomicReference<>();
            AtomicReference<int[]> readsRef    = new AtomicReference<>(new int[]{-1, -1});

            Thread txA = new Thread(() -> {
                try {
                    readsRef.set(tx.repeatableTxA(txAFirstRead, txBCommitted));
                } catch (Exception e) {
                    error.set(e);
                }
            });

            Thread txB = new Thread(() -> {
                try {
                    tx.repeatableTxB(txAFirstRead);
                } catch (Exception e) {
                    error.set(e);
                } finally {
                    txBCommitted.countDown();
                }
            });

            txA.start(); txB.start();
            txA.join(6000); txB.join(6000);
            checkError(error);

            int read1 = readsRef.get()[0], read2 = readsRef.get()[1];
            return new DemoResult(
                "不可重复读（已解决）",
                "REPEATABLE READ",
                "在 txA 两次读取之间，将 alice 的 age 改为 99 并提交",
                "在同一事务中两次读取 alice 的 age",
                read1 + " → " + read2,
                "20 → 20",
                read1 != read2,
                "REPEATABLE READ 通过 MVCC 快照保证两次读一致，txA 始终读到 " + read1
            );
        } catch (RuntimeException e) {
            throw e;
        } catch (Exception e) {
            throw new RuntimeException("演示执行失败", e);
        } finally {
            tearDown();
        }
    }

    @Override
    public DemoResult phantomReadProblem() {
        try {
            setUp();
            CountDownLatch txAFirstRead = new CountDownLatch(1);
            CountDownLatch txBCommitted = new CountDownLatch(1);
            AtomicReference<Exception> error    = new AtomicReference<>();
            AtomicReference<int[]> countsRef    = new AtomicReference<>(new int[]{-1, -1});

            Thread txA = new Thread(() -> {
                try {
                    countsRef.set(tx.phantomTxA(txAFirstRead, txBCommitted));
                } catch (Exception e) {
                    error.set(e);
                }
            });

            Thread txB = new Thread(() -> {
                try {
                    tx.phantomTxB(txAFirstRead);
                } catch (Exception e) {
                    error.set(e);
                } finally {
                    txBCommitted.countDown();
                }
            });

            txA.start(); txB.start();
            txA.join(6000); txB.join(6000);
            checkError(error);

            int count1 = countsRef.get()[0], count2 = countsRef.get()[1];
            return new DemoResult(
                "幻读",
                "REPEATABLE READ + FOR UPDATE",
                "插入新用户 iso_demo_bob 并提交",
                "两次查询 iso_demo_% 的总行数（第二次用 FOR UPDATE）",
                count1 + " → " + count2,
                "1 → 1",
                count1 != count2,
                "第一次快照读为 " + count1 + " 行，FOR UPDATE 当前读绕过 MVCC 看到 " +
                count2 + " 行，多出的是幻行"
            );
        } catch (RuntimeException e) {
            throw e;
        } catch (Exception e) {
            throw new RuntimeException("演示执行失败", e);
        } finally {
            tearDown();
        }
    }

    @Override
    public DemoResult phantomReadSolution() {
        try {
            setUp();
            CountDownLatch txALocked  = new CountDownLatch(1);
            CountDownLatch txBStarted = new CountDownLatch(1);
            AtomicLong txBBlockedMs   = new AtomicLong(0);
            AtomicReference<Exception> error = new AtomicReference<>();

            Thread txA = new Thread(() -> {
                try {
                    tx.serializableTxA(txALocked, txBStarted);
                } catch (Exception e) {
                    error.set(e);
                }
            });

            Thread txB = new Thread(() -> {
                try {
                    tx.serializableTxB(txALocked, txBStarted, txBBlockedMs);
                } catch (Exception e) {
                    error.set(e);
                }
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
}
