package com.phil.learning.support;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.TimeUnit;

/** 教学示例的等待和清理工具；工作线程异常通过 Future 传回调用者。 */
public final class DemoSupport {
    private DemoSupport() { }

    public static void check(boolean condition, String message) {
        if (!condition) throw new IllegalStateException(message);
    }

    public static void await(CountDownLatch latch) throws InterruptedException {
        check(latch.await(5, TimeUnit.SECONDS), "等待信号超时；断点调试时可调大超时");
    }

    public static void join(Thread thread) throws InterruptedException {
        thread.join(5_000);
        if (thread.isAlive()) {
            thread.interrupt();
            throw new IllegalStateException("线程未退出：" + thread.getName());
        }
    }

    public static void awaitState(Thread thread, Thread.State expected) throws InterruptedException {
        long deadline = System.nanoTime() + TimeUnit.SECONDS.toNanos(5);
        while (thread.getState() != expected && System.nanoTime() < deadline) Thread.sleep(1);
        check(thread.getState() == expected, "未观察到线程状态 " + expected);
        System.out.println(thread.getName() + " -> " + thread.getState());
    }

    public static void close(ExecutorService pool) throws InterruptedException {
        pool.shutdown();
        if (!pool.awaitTermination(5, TimeUnit.SECONDS)) {
            pool.shutdownNow();
            check(pool.awaitTermination(5, TimeUnit.SECONDS), "线程池未退出");
        }
    }

    public static void runWorkers(int count, Worker worker) throws Exception {
        // 任务数固定且很小；生产环境的线程池选型见 Day7。
        ExecutorService pool = Executors.newFixedThreadPool(count);
        CountDownLatch start = new CountDownLatch(1);
        List<Future<Void>> futures = new ArrayList<>();
        try {
            for (int i = 0; i < count; i++) {
                int index = i;
                futures.add(pool.submit(() -> {
                    await(start);
                    worker.run(index);
                    return null;
                }));
            }
            start.countDown();
            for (Future<Void> future : futures) future.get(10, TimeUnit.SECONDS);
        } finally {
            pool.shutdownNow();
            close(pool);
        }
    }

    @FunctionalInterface
    public interface Worker {
        void run(int index) throws Exception;
    }
}
