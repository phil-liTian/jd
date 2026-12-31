package com.example.demo.service;

import com.example.demo.mapper.ProductMapper;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.*;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest
class RedissonLockDemoServiceTest {

    @Autowired
    private RedissonLockDemoService redissonLockDemoService;

    @Autowired
    private ProductMapper productMapper;

    private static final Long PRODUCT_ID = 1L;
    private static final int INITIAL_STOCK = 100;
    private static final int THREAD_COUNT = 10;

    @BeforeEach
    void resetStock() {
        productMapper.updateStock(PRODUCT_ID, INITIAL_STOCK);
    }

    @Test
    void testNoLockOversell() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);
        List<Exception> errors = new CopyOnWriteArrayList<>();

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductNoLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    errors.add(e);
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        assertTrue(doneLatch.await(10, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        System.out.println("[NoLock] 最终 stock=" + finalStock + "（预期超卖，即不为90）");
    }

    @Test
    void testJvmLockCorrect() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductJvmLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    // 忽略异常（库存不足时）
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        assertTrue(doneLatch.await(10, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        assertEquals(INITIAL_STOCK - THREAD_COUNT, finalStock,
                "JVM 锁单机并发：最终 stock 应精确等于 " + (INITIAL_STOCK - THREAD_COUNT));
    }

    @Test
    void testRedissonLockCorrect() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductRedissonLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    // 忽略异常（库存不足时）
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        // deductRedissonLock 每次 sleep 2s，10 个线程串行约需 20s
        assertTrue(doneLatch.await(60, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        assertEquals(INITIAL_STOCK - THREAD_COUNT, finalStock,
                "Redisson 分布式锁：最终 stock 应精确等于 " + (INITIAL_STOCK - THREAD_COUNT));
    }
}
