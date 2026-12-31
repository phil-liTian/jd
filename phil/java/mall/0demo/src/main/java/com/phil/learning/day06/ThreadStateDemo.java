package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.atomic.AtomicReference;

/** 通过信号协调观察六种状态。状态是瞬时观测，不能当作业务同步机制。 */
public class ThreadStateDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 六种线程状态、sleep / wait ===");
        demonstrateRunnable();
        demonstrateWaitAndBlocked();
        demonstrateSleep();
    }

    private static void demonstrateRunnable() throws Exception {
        AtomicReference<Boolean> running = new AtomicReference<>(true);
        Thread worker = new Thread(() -> {
            while (running.get()) Thread.onSpinWait();
        }, "runnable-observer");
        System.out.println(worker.getName() + " -> " + worker.getState()); // NEW
        worker.start();
        try {
            DemoSupport.awaitState(worker, Thread.State.RUNNABLE);
        } finally {
            running.set(false);
            DemoSupport.join(worker);
        }
        System.out.println(worker.getName() + " -> " + worker.getState()); // TERMINATED
    }

    private static void demonstrateWaitAndBlocked() throws Exception {
        Object monitor = new Object();
        CountDownLatch ready = new CountDownLatch(1);
        AtomicReference<Throwable> failure = new AtomicReference<>();
        boolean[] released = {false}; // 只在 synchronized(monitor) 内访问，受同一把锁保护。
        Thread waiter = new Thread(() -> {
            try {
                synchronized (monitor) {
                    ready.countDown();
                    while (!released[0]) monitor.wait(); // 必须持锁；wait 释放这把监视器锁。
                }
            } catch (Throwable e) { failure.set(e); }
        }, "monitor-waiter");
        waiter.start();
        try {
            DemoSupport.await(ready);
            DemoSupport.awaitState(waiter, Thread.State.WAITING);
            synchronized (monitor) {
                released[0] = true;
                monitor.notifyAll(); // 通知后，本线程仍持锁；waiter 还不能继续执行。
                DemoSupport.awaitState(waiter, Thread.State.BLOCKED); // 等待重新取得监视器锁。
            }
        } finally {
            synchronized (monitor) {
                released[0] = true;
                monitor.notifyAll();
            }
            DemoSupport.join(waiter);
        }
        DemoSupport.check(failure.get() == null, "等待线程失败：" + failure.get());
    }

    private static void demonstrateSleep() throws Exception {
        Object monitor = new Object();
        CountDownLatch sleeping = new CountDownLatch(1);
        AtomicReference<Throwable> failure = new AtomicReference<>();
        Thread sleeper = new Thread(() -> {
            synchronized (monitor) {
                sleeping.countDown();
                try {
                    Thread.sleep(30_000); // 主线程观察后会 interrupt，实际无需等 30 秒。
                } catch (InterruptedException expected) {
                    Thread.currentThread().interrupt(); // 保留中断标记后退出。
                }
            }
        }, "monitor-sleeper");
        Thread contender = new Thread(() -> {
            try { synchronized (monitor) { System.out.println("竞争线程终于取得 sleep 持有的锁"); } }
            catch (Throwable e) { failure.set(e); }
        }, "sleep-lock-contender");
        sleeper.start();
        try {
            DemoSupport.await(sleeping);
            DemoSupport.awaitState(sleeper, Thread.State.TIMED_WAITING);
            contender.start();
            DemoSupport.awaitState(contender, Thread.State.BLOCKED);
            System.out.println("sleep 不释放监视器锁，wait 会释放调用对象的监视器锁。");
        } finally {
            sleeper.interrupt();
            DemoSupport.join(sleeper);
            if (contender.getState() != Thread.State.NEW) DemoSupport.join(contender);
        }
        DemoSupport.check(failure.get() == null, "竞争线程失败：" + failure.get());
    }
}
