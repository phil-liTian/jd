package com.phil.learning.day07;

import com.phil.learning.support.DemoSupport;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicStampedReference;

/** CAS 是“比较旧值并更新”；版本戳用来识别 A -> B -> A 的历史变化。 */
public class CasAndAbaDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day7 CAS 与 ABA ===");
        AtomicInteger counter = new AtomicInteger();
        DemoSupport.runWorkers(4, index -> {
            for (int i = 0; i < 1_000; i++) {
                int old;
                do { old = counter.get(); }
                while (!counter.compareAndSet(old, old + 1)); // 失败后重读，不继续用过期值。
            }
        });
        DemoSupport.check(counter.get() == 4_000, "CAS 计数不正确");
        System.out.println("CAS 循环计数=" + counter.get());

        // 在一个线程中按固定顺序模拟两个执行者，重点观察比较数据，而非调度概率。
        AtomicInteger value = new AtomicInteger(1);
        int staleSnapshot = value.get(); // 执行者甲记住 A=1，然后暂时停止。
        value.compareAndSet(1, 2); // 执行者乙把 A 改为 B。
        value.compareAndSet(2, 1); // 执行者乙又恢复为 A。
        boolean undetected = value.compareAndSet(staleSnapshot, 3);
        System.out.println("普通 CAS 未发现中间变化，仍成功=" + undetected);

        AtomicStampedReference<String> stamped = new AtomicStampedReference<>("A", 0);
        int[] stampHolder = new int[1];
        String original = stamped.get(stampHolder); // 一次读取值与版本，避免分开读取的不一致。
        int originalStamp = stampHolder[0];
        DemoSupport.check(stamped.compareAndSet("A", "B", 0, 1), "第一步版本更新失败");
        DemoSupport.check(stamped.compareAndSet("B", "A", 1, 2), "第二步版本更新失败");
        boolean accepted = stamped.compareAndSet(original, "C", originalStamp, originalStamp + 1);
        DemoSupport.check(!accepted && undetected, "ABA 演示不正确");
        System.out.println("带版本戳 CAS 拒绝旧快照=" + !accepted + "，当前版本=" + stamped.getStamp());
        System.out.println("这里使用同一字符串引用；AtomicStampedReference 比较引用与 stamp，不调用 equals。");
    }
}
