package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.CyclicBarrier;
import java.util.concurrent.TimeUnit;

/** 对比共享计数器的丢失更新，以及 synchronized 如何保护完整的读改写。 */
public class CounterRaceDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 多线程计数：问题与加锁修复 ===");
        demonstrateLostUpdate();
        demonstrateSynchronized();
        verifyManyIncrements();
    }

    private static void demonstrateLostUpdate() throws Exception {
        System.out.println("\n1. 不加锁：两个线程都读到 0，最后都写入 1");
        UnsafeCounter counter = new UnsafeCounter();
        CyclicBarrier bothRead = new CyclicBarrier(2);
        int[] previousValues = new int[2];
        DemoSupport.runWorkers(2, index -> {
            // count++ 实际包含读取、加一、写回；这里展开，便于设置断点。
            int previous = counter.count;
            previousValues[index] = previous;
            // 教学用屏障：确保两个线程都读完之后才写回，稳定复现丢失更新。
            // 它只安排执行顺序，没有把整个读改写变成互斥操作。
            bothRead.await(30, TimeUnit.SECONDS);
            counter.count = previous + 1;
        });
        // 等工作线程结束再打印，避免控制台输出干扰要观察的交错过程。
        for (int i = 0; i < previousValues.length; i++) {
            System.out.printf("线程%d：读取 %d → 加一 → 写回 %d%n",
                    i + 1, previousValues[i], previousValues[i] + 1);
        }
        System.out.println("期望结果：2，实际结果：" + counter.count);
        DemoSupport.check(counter.count == 1, "应稳定复现一次丢失更新");
    }

    private static void demonstrateSynchronized() throws Exception {
        System.out.println("\n2. 加同一把锁：后一个线程读取前一个线程更新后的值");
        LockedCounter counter = new LockedCounter();
        int[] previousValues = new int[2];
        DemoSupport.runWorkers(2, index -> previousValues[index] = counter.increment());
        for (int i = 0; i < previousValues.length; i++) {
            System.out.printf("线程%d（持锁）：读取 %d → 加一 → 写回 %d%n",
                    i + 1, previousValues[i], previousValues[i] + 1);
        }
        System.out.println("期望结果：2，实际结果：" + counter.getCount());
        System.out.println("先取得锁的线程读到 0，后取得锁的读到 1；线程编号不代表执行顺序。");
        DemoSupport.check(counter.getCount() == 2, "加锁后不能丢失更新");
    }

    private static void verifyManyIncrements() throws Exception {
        LockedCounter counter = new LockedCounter();
        int threads = 4;
        int incrementsPerThread = 10_000;
        // 四个线程必须共享这一个 counter，才能使用同一把锁保护同一个数值。
        DemoSupport.runWorkers(threads, index -> {
            for (int i = 0; i < incrementsPerThread; i++) counter.increment();
        });
        int expected = threads * incrementsPerThread;
        System.out.printf("%n3. %d 个线程各加 %d 次：期望 %d，实际 %d%n",
                threads, incrementsPerThread, expected, counter.getCount());
        DemoSupport.check(counter.getCount() == expected, "多线程累计计数错误");
    }

    private static class UnsafeCounter {
        private int count;
    }

    public static class LockedCounter {
        private final Object lock = new Object();
        private int count;

        /** 返回更新前的值，便于观察；业务更新的三步全部在锁内。 */
        public int increment() {
            synchronized (lock) {
                int previous = count; // 在这里设置断点，建议只暂停当前线程。
                count = previous + 1;
                return previous;
            } // 正常返回或发生异常，离开同步块都会释放锁。
        }

        public int getCount() {
            synchronized (lock) {
                return count;
            }
        }
    }
}
