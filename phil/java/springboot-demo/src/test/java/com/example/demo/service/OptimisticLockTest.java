package com.example.demo.service;

import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import javax.sql.DataSource;
import java.sql.*;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

@SpringBootTest
class OptimisticLockTest {

    @Autowired
    private OptimisticLockService optimisticLockService;

    @Autowired
    private DataSource dataSource;

    private static final long PRODUCT_ID = 999L;
    private static final int INITIAL_STOCK = 10;
    private static final int THREAD_COUNT = 50;

    @BeforeEach
    void setUp() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM product WHERE id = " + PRODUCT_ID);
            stmt.execute("INSERT INTO product(id, name, stock, version) VALUES("
                    + PRODUCT_ID + ", 'TestItem', " + INITIAL_STOCK + ", 0)");
        }
    }

    @AfterEach
    void tearDown() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM product WHERE id = " + PRODUCT_ID);
        }
    }

    /**
     * 50 个线程并发扣同一商品库存（初始 10）。
     * 乐观锁保证：无超卖，成功次数 + 剩余库存 = 初始库存（守恒）。
     */
    @Test
    void deductStock_concurrent_exactlyInitialStockSucceed() throws Exception {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);
        AtomicInteger successCount = new AtomicInteger(0);
        AtomicInteger failCount = new AtomicInteger(0);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    optimisticLockService.deductStock(PRODUCT_ID);
                    successCount.incrementAndGet();
                } catch (RuntimeException e) {
                    failCount.incrementAndGet();
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                    failCount.incrementAndGet();
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        boolean completed = doneLatch.await(30, TimeUnit.SECONDS);
        executor.shutdown();
        executor.awaitTermination(5, TimeUnit.SECONDS);
        assertTrue(completed, "测试超时：并非所有线程在 30s 内完成");

        int finalStock = queryStock();
        int success = successCount.get();
        int fail = failCount.get();

        // 核心断言：无超卖，守恒定律成立
        assertTrue(finalStock >= 0, "最终库存不能为负（超卖）");
        assertTrue(success <= INITIAL_STOCK, "成功次数不能超过初始库存");
        assertEquals(INITIAL_STOCK, success + finalStock,
                "成功次数 + 剩余库存应等于初始库存（守恒）");
        assertEquals(THREAD_COUNT - success, fail,
                "失败次数应为总线程数减去成功次数");
    }

    private int queryStock() throws Exception {
        try (Connection conn = dataSource.getConnection();
             PreparedStatement ps = conn.prepareStatement(
                     "SELECT stock FROM product WHERE id = ?")) {
            ps.setLong(1, PRODUCT_ID);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) return rs.getInt("stock");
                throw new RuntimeException("商品不存在: " + PRODUCT_ID);
            }
        }
    }
}
