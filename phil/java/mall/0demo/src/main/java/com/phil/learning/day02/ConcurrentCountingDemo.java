package com.phil.learning.day02;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.CyclicBarrier;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.LongAdder;

/** 线程安全的 Map 不代表 get + put 的组合操作原子；用 merge 或 LongAdder 累加。 */
public class ConcurrentCountingDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== 05 ConcurrentHashMap 多线程计数 ===");
        demonstrateLostUpdate();
        demonstrateMerge();
        demonstrateLongAdder();
    }

    private static void demonstrateLostUpdate() throws Exception {
        ConcurrentHashMap<String, Integer> counts = new ConcurrentHashMap<>();
        counts.put("java", 0);
        CyclicBarrier bothRead = new CyclicBarrier(2);
        runWorkers(2, () -> {
            int oldValue = counts.get("java"); // 两个线程都先读到 0
            bothRead.await(5, TimeUnit.SECONDS); // 确定性复现，避免依赖线程调度碰运气
            counts.put("java", oldValue + 1); // 两次 put 都写 1，丢失一次累加
        });
        System.out.println("反例 get + put：期望 2，实际 " + counts.get("java"));
        checkCount("组合操作反例", counts.get("java"), 1);
    }

    private static void demonstrateMerge() throws Exception {
        int threads = 4;
        int increments = 10_000;
        ConcurrentHashMap<String, Integer> counts = new ConcurrentHashMap<>();
        runWorkers(threads, () -> {
            for (int i = 0; i < increments; i++) {
                counts.merge("java", 1, Integer::sum); // 单次 merge 原子地更新这个 key
            }
        });
        int actual = counts.get("java");
        System.out.println("merge：期望 " + threads * increments + "，实际 " + actual);
        checkCount("merge", actual, threads * increments);
    }

    private static void demonstrateLongAdder() throws Exception {
        int threads = 4;
        int increments = 10_000;
        ConcurrentHashMap<String, LongAdder> counts = new ConcurrentHashMap<>();
        runWorkers(threads, () -> {
            for (int i = 0; i < increments; i++) {
                counts.computeIfAbsent("java", key -> new LongAdder()).increment();
            }
        });
        // 所有 Future 完成后再读取最终总数；并发更新中的 sum 不是原子快照。
        long actual = counts.get("java").sum();
        System.out.println("computeIfAbsent + LongAdder：期望 " + threads * increments + "，实际 " + actual);
        checkCount("LongAdder", actual, threads * increments);
        System.out.println("本例计数期间不删除或替换 LongAdder；高竞争统计可用此模式。");
    }

    private static void checkCount(String name, long actual, long expected) {
        if (actual != expected) {
            throw new IllegalStateException(name + "：期望 " + expected + "，实际 " + actual);
        }
    }

    private static void runWorkers(int threads, Worker worker) throws Exception {
        // 有限数量的教学任务。生产环境应根据负载显式配置 ThreadPoolExecutor 与队列容量。
        ExecutorService pool = Executors.newFixedThreadPool(threads);
        List<Future<Void>> futures = new ArrayList<>();
        try {
            for (int i = 0; i < threads; i++) {
                futures.add(pool.submit(() -> {
                    worker.run();
                    return null;
                }));
            }
            for (Future<Void> future : futures) {
                future.get(10, TimeUnit.SECONDS); // 等待完成，也把子线程异常传回主线程
            }
        } finally {
            pool.shutdownNow();
            if (!pool.awaitTermination(5, TimeUnit.SECONDS)) {
                throw new IllegalStateException("工作线程未按时退出");
            }
        }
    }

    @FunctionalInterface
    private interface Worker {
        void run() throws Exception;
    }
}
