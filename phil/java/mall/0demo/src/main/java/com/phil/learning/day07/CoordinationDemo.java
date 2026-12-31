package com.phil.learning.day07;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.CyclicBarrier;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.Semaphore;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.ArrayList;
import java.util.List;

/** CountDownLatch 一次性等待；CyclicBarrier 多轮集合；Semaphore 限制同时进入数量。 */
public class CoordinationDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day7 并发协调工具 ===");
        demonstrateLatch();
        demonstrateBarrier();
        demonstrateSemaphore();
    }

    private static void demonstrateLatch() throws Exception {
        CountDownLatch finished = new CountDownLatch(3);
        ExecutorService pool = Executors.newFixedThreadPool(3);
        List<Future<Integer>> results = new ArrayList<>();
        try {
            for (int i = 1; i <= 3; i++) {
                int value = i;
                results.add(pool.submit(() -> {
                    try { return value * value; }
                    finally { finished.countDown(); } // 即使失败也释放等待；Future 仍保存异常。
                }));
            }
            DemoSupport.await(finished);
            int sum = 0;
            for (Future<Integer> future : results) sum += future.get(5, TimeUnit.SECONDS);
            DemoSupport.check(sum == 14, "Latch 任务结果不正确");
            System.out.println("CountDownLatch 等待三个任务，平方和=" + sum + "，剩余计数=" + finished.getCount());
        } finally { pool.shutdownNow(); DemoSupport.close(pool); }
    }

    private static void demonstrateBarrier() throws Exception {
        AtomicInteger rounds = new AtomicInteger();
        CyclicBarrier barrier = new CyclicBarrier(3, () ->
                System.out.println("CyclicBarrier 完成第 " + rounds.incrementAndGet() + " 轮集合"));
        DemoSupport.runWorkers(3, index -> {
            for (int round = 0; round < 2; round++) barrier.await(5, TimeUnit.SECONDS);
        });
        DemoSupport.check(rounds.get() == 2, "屏障轮数不正确");
    }

    private static void demonstrateSemaphore() throws Exception {
        Semaphore permits = new Semaphore(2);
        CountDownLatch initialPair = new CountDownLatch(2);
        AtomicInteger active = new AtomicInteger();
        AtomicInteger maximum = new AtomicInteger();
        DemoSupport.runWorkers(4, index -> {
            DemoSupport.check(permits.tryAcquire(5, TimeUnit.SECONDS), "获取许可证超时");
            try {
                int now = active.incrementAndGet();
                maximum.accumulateAndGet(now, Math::max);
                try {
                    initialPair.countDown(); // 前两位持有许可直到都到达，稳定观察到并发数 2。
                    DemoSupport.await(initialPair);
                } finally { active.decrementAndGet(); }
            } finally { permits.release(); } // 只有成功 acquire 才归还许可。
        });
        DemoSupport.check(maximum.get() == 2 && permits.availablePermits() == 2, "许可数或并发数不正确");
        System.out.println("Semaphore 最大同时进入数=" + maximum.get() + "，最终许可数=" + permits.availablePermits());
    }
}
