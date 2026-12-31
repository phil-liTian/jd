package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.locks.Condition;
import java.util.concurrent.locks.ReentrantLock;

/** 用 ReentrantLock 的两个 Condition 实现有界缓冲区。 */
public class ProducerConsumerDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 生产者消费者 ===");
        BoundedBuffer buffer = new BoundedBuffer(3);
        List<Integer> consumed = new ArrayList<>(); // 仅消费者修改，主线程等 Future 完成后读取。
        DemoSupport.runWorkers(2, index -> {
            for (int value = 1; value <= 20; value++) {
                if (index == 0) buffer.put(value);
                else consumed.add(buffer.take());
            }
        });
        for (int i = 0; i < 20; i++) DemoSupport.check(consumed.get(i) == i + 1, "FIFO 顺序不正确");
        DemoSupport.check(buffer.maxObservedSize <= 3, "超过缓冲区容量");
        System.out.println("消费结果=" + consumed + "，最大缓冲元素数=" + buffer.maxObservedSize);
    }

    private static class BoundedBuffer {
        private final ReentrantLock lock = new ReentrantLock();
        private final Condition notFull = lock.newCondition();
        private final Condition notEmpty = lock.newCondition();
        private final ArrayDeque<Integer> queue = new ArrayDeque<>();
        private final int capacity;
        private int maxObservedSize;

        private BoundedBuffer(int capacity) { this.capacity = capacity; }

        private void put(int value) throws InterruptedException {
            lock.lockInterruptibly();
            try {
                long remaining = TimeUnit.SECONDS.toNanos(5);
                while (queue.size() == capacity) {
                    DemoSupport.check(remaining > 0, "等待缓冲区空间超时");
                    remaining = notFull.awaitNanos(remaining); // 等待期间释放 lock，返回前重新取得。
                }
                queue.addLast(value);
                maxObservedSize = Math.max(maxObservedSize, queue.size());
                notEmpty.signalAll(); // 只通知等待“非空”条件的线程。
            } finally { lock.unlock(); }
        }

        private int take() throws InterruptedException {
            lock.lockInterruptibly();
            try {
                long remaining = TimeUnit.SECONDS.toNanos(5);
                while (queue.isEmpty()) {
                    DemoSupport.check(remaining > 0, "等待生产数据超时");
                    remaining = notEmpty.awaitNanos(remaining);
                }
                int value = queue.removeFirst();
                notFull.signalAll();
                return value;
            } finally { lock.unlock(); }
        }
    }
}
