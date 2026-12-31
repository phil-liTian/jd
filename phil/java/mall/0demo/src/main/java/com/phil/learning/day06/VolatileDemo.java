package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.CyclicBarrier;
import java.util.concurrent.TimeUnit;

/** volatile 提供可见性和相关有序性，但读改写计数不是原子操作。 */
public class VolatileDemo {
    private volatile boolean stop;
    private volatile int count;

    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 volatile 的边界 ===");
        VolatileDemo demo = new VolatileDemo();
        CountDownLatch started = new CountDownLatch(1);
        Thread worker = new Thread(() -> {
            started.countDown();
            while (!demo.stop) Thread.onSpinWait(); // 读取 volatile，观察其他线程的写入。
            System.out.println("工作线程观察到 stop=true，退出循环");
        }, "volatile-worker");
        worker.start();
        try { DemoSupport.await(started); }
        finally {
            demo.stop = true;
            DemoSupport.join(worker);
        }
        CyclicBarrier bothRead = new CyclicBarrier(2);
        DemoSupport.runWorkers(2, index -> {
            int previous = demo.count; // 两个线程都读取 0。
            bothRead.await(5, TimeUnit.SECONDS);
            demo.count = previous + 1; // 相当于将 count++ 的“读、加、写”拆开：都写入 1。
        });
        DemoSupport.check(demo.count == 1, "未复现预期丢失更新");
        System.out.println("volatile 读改写：两次累加期望 2，实际=" + demo.count);
        System.out.println("去掉 volatile 的普通字段读取没有相同保障，但不能保证每次实验都出现故障。");
        System.out.println("本例用屏障稳定展示非原子性；屏障本身也有同步语义，不能用它证明普通字段可见性。");
    }
}
