package com.phil.learning.day07;

import com.phil.learning.support.DemoSupport;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ArrayBlockingQueue;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.Future;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.ThreadFactory;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicReference;

/** 显式构造线程池，并用信号稳定展示“核心 -> 排队 -> 最大 -> 拒绝”流程。 */
public class ThreadPoolDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day7 ThreadPoolExecutor ===");
        runHundredTasks();
        demonstrateExecutionOrder();
    }

    public static ThreadFactory namedFactory(String prefix) {
        AtomicInteger number = new AtomicInteger();
        return task -> new Thread(task, prefix + "-" + number.incrementAndGet());
    }

    private static void runHundredTasks() throws Exception {
        ThreadPoolExecutor pool = new ThreadPoolExecutor(
                4, // corePoolSize：核心线程数。
                4, // maximumPoolSize：最大线程数；相同值构成固定大小池。
                30, // keepAliveTime：空闲非核心线程存活时间；这里默认核心线程不超时。
                TimeUnit.SECONDS, // unit：存活时间单位。
                new ArrayBlockingQueue<>(128), // workQueue：有界任务队列。
                namedFactory("fixed-worker"), // threadFactory：创建并命名工作线程。
                new ThreadPoolExecutor.AbortPolicy()); // handler：拒绝策略。
        List<Future<Integer>> results = new ArrayList<>();
        try {
            for (int i = 0; i < 100; i++) {
                int value = i;
                results.add(pool.submit(() -> value * value));
            }
            int sum = 0;
            for (Future<Integer> result : results) sum += result.get(5, TimeUnit.SECONDS);
            DemoSupport.check(sum == 328_350, "100 个任务平方和不正确");
            System.out.println("固定 4 个工作线程完成 100 个任务，平方和=" + sum);
        } finally { pool.shutdownNow(); DemoSupport.close(pool); }
    }

    private static void demonstrateExecutionOrder() throws Exception {
        CountDownLatch started = new CountDownLatch(2);
        CountDownLatch release = new CountDownLatch(1);
        AtomicInteger completed = new AtomicInteger();
        AtomicReference<Throwable> failure = new AtomicReference<>();
        ThreadPoolExecutor pool = new ThreadPoolExecutor(1, 2, 10, TimeUnit.SECONDS,
                new ArrayBlockingQueue<>(1), namedFactory("flow-worker"), new ThreadPoolExecutor.AbortPolicy());
        Runnable blocking = () -> {
            started.countDown();
            try { DemoSupport.await(release); completed.incrementAndGet(); }
            catch (Throwable e) { failure.compareAndSet(null, e); }
        };
        try {
            pool.execute(blocking); // A：创建核心线程，任务保持阻塞。
            pool.execute(completed::incrementAndGet); // B：核心数已到，进入长度为 1 的队列。
            pool.execute(blocking); // C：队列已满，创建第二个（非核心）线程。
            DemoSupport.await(started);
            DemoSupport.check(pool.getPoolSize() == 2 && pool.getQueue().size() == 1, "未形成预期饱和状态");
            System.out.println("A/C 正在执行，B 排队：poolSize=" + pool.getPoolSize() + "，queueSize=" + pool.getQueue().size());
            boolean rejected = false;
            try { pool.execute(() -> { throw new AssertionError("D 不应被执行"); }); }
            catch (RejectedExecutionException expected) { rejected = true; }
            DemoSupport.check(rejected, "第 4 个任务应被拒绝");
            System.out.println("D：队列已满且线程数达到 maximumPoolSize，触发拒绝。");
        } finally {
            release.countDown();
            DemoSupport.close(pool);
        }
        DemoSupport.check(failure.get() == null && completed.get() == 3, "流程示例任务未正确完成：" + failure.get());
    }
}
