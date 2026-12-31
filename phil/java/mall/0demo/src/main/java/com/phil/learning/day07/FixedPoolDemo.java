package com.phil.learning.day07;

import com.phil.learning.support.DemoSupport;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ArrayBlockingQueue;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.Callable;
import java.util.concurrent.Future;
import java.util.concurrent.FutureTask;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.TimeUnit;

/** 手写教学版固定线程池：任务队列、工作循环、Future 和有序关闭。 */
public class FixedPoolDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day7 手写固定线程池 ===");
        List<Future<Integer>> results = new ArrayList<>();
        try (SimpleFixedPool pool = new SimpleFixedPool(3, 128)) {
            for (int i = 0; i < 100; i++) {
                int value = i;
                results.add(pool.submit(() -> value));
            }
            int sum = 0;
            for (Future<Integer> result : results) sum += result.get(5, TimeUnit.SECONDS);
            DemoSupport.check(sum == 4_950, "手写池任务结果不正确");
            System.out.println("3 个工作线程完成 100 个任务，总和=" + sum);
            Future<Integer> failing = pool.submit(() -> { throw new IllegalArgumentException("任务故意失败"); });
            try { failing.get(5, TimeUnit.SECONDS); }
            catch (java.util.concurrent.ExecutionException expected) {
                System.out.println("Future 保存任务异常，工作线程继续服务：" + expected.getCause());
            }
            DemoSupport.check(pool.submit(() -> 42).get(5, TimeUnit.SECONDS) == 42, "失败后工作线程未继续运行");
        }
    }

    public static class SimpleFixedPool implements AutoCloseable {
        private final BlockingQueue<Runnable> queue;
        private final List<Thread> workers = new ArrayList<>();
        private final Object lifecycle = new Object();
        private volatile boolean closed;

        public SimpleFixedPool(int threads, int queueCapacity) {
            if (threads <= 0 || queueCapacity <= 0) throw new IllegalArgumentException("线程数与队列容量必须大于 0");
            queue = new ArrayBlockingQueue<>(queueCapacity);
            for (int i = 1; i <= threads; i++) {
                Thread worker = new Thread(this::work, "handmade-worker-" + i);
                workers.add(worker);
                worker.start();
            }
        }

        public <T> Future<T> submit(Callable<T> task) {
            FutureTask<T> future = new FutureTask<>(java.util.Objects.requireNonNull(task));
            synchronized (lifecycle) {
                // 与 close 共用一把锁，防止关闭检查后又提交任务。
                if (closed || !queue.offer(future)) throw new RejectedExecutionException("线程池已关闭或队列已满");
            }
            return future;
        }

        private void work() {
            try {
                while (!closed || !queue.isEmpty()) {
                    Runnable task = queue.poll(100, TimeUnit.MILLISECONDS);
                    if (task != null) task.run(); // FutureTask 会记录结果或异常，不让业务异常杀死 worker。
                }
            } catch (InterruptedException e) { Thread.currentThread().interrupt(); }
        }

        @Override
        public void close() throws InterruptedException {
            synchronized (lifecycle) { closed = true; }
            long deadline = System.nanoTime() + TimeUnit.SECONDS.toNanos(5);
            try {
                for (Thread worker : workers) {
                    long remaining = deadline - System.nanoTime();
                    if (remaining > 0) worker.join(Math.max(1, TimeUnit.NANOSECONDS.toMillis(remaining)));
                }
                boolean terminated = workers.stream().noneMatch(Thread::isAlive);
                if (!terminated) throw new IllegalStateException("手写池关闭超时：任务必须能结束或响应中断");
            } finally {
                for (Thread worker : workers) if (worker.isAlive()) worker.interrupt();
                Runnable queued;
                while ((queued = queue.poll()) != null) {
                    if (queued instanceof Future<?> future) future.cancel(false);
                }
            }
        }
    }
}
