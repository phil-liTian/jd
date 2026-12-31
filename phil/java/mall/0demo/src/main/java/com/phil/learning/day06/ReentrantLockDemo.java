package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.locks.ReentrantLock;

/** 可重入、持锁次数、公平配置及限时获取锁。 */
public class ReentrantLockDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 ReentrantLock ===");
        ReentrantLock lock = new ReentrantLock(true); // 公平配置，未承诺线程调度严格按开始顺序。
        lock.lock();
        try {
            System.out.println("第一层持锁次数=" + lock.getHoldCount() + "，fair=" + lock.isFair());
            lock.lock(); // 同一线程再次取得同一把锁，不会把自己阻塞。
            try { System.out.println("第二层持锁次数=" + lock.getHoldCount()); }
            finally { lock.unlock(); }
            System.out.println("退出第二层后持锁次数=" + lock.getHoldCount());
            DemoSupport.runWorkers(1, index -> {
                boolean acquired = lock.tryLock(100, TimeUnit.MILLISECONDS);
                try {
                    System.out.println("其他线程限时取锁成功=" + acquired);
                    DemoSupport.check(!acquired, "主线程持锁期间不应取得锁");
                } finally {
                    if (acquired) lock.unlock();
                }
            });
        } finally {
            lock.unlock(); // 每次成功 lock 都要匹配一次 unlock，放在 finally 内。
        }
        DemoSupport.check(!lock.isLocked(), "锁未完全释放");
        System.out.println("完全释放后 isLocked=" + lock.isLocked());
        System.out.println("synchronized 也可重入；Lock 额外提供限时、可中断获取和多个 Condition。");
    }
}
