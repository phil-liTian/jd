package com.phil.learning.day06;

import com.phil.learning.support.DemoSupport;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;

/** synchronized + wait/notifyAll：两个线程严格交替输出 1–100。 */
public class AlternatingPrintDemo {
    private final Object monitor = new Object();
    private final List<Integer> output = new ArrayList<>();
    private int next = 1;

    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day6 两个线程交替打印 1–100 ===");
        AlternatingPrintDemo demo = new AlternatingPrintDemo();
        DemoSupport.runWorkers(2, index -> demo.print(index == 0 ? 1 : 0));
        DemoSupport.check(demo.output.size() == 100, "输出数量不正确");
        for (int i = 0; i < 100; i++) DemoSupport.check(demo.output.get(i) == i + 1, "输出顺序不正确");
        System.out.println("已校验：100 个数字连续递增，奇偶线程交替执行。");
    }

    private void print(int parity) throws InterruptedException {
        while (true) {
            synchronized (monitor) {
                long deadline = System.nanoTime() + TimeUnit.SECONDS.toNanos(5);
                // while 防止虚假唤醒；唤醒只意味着重新检查条件，并不保证轮到自己。
                while (next <= 100 && next % 2 != parity) {
                    DemoSupport.check(System.nanoTime() < deadline, "等待另一打印线程超时");
                    monitor.wait(100);
                }
                if (next > 100) {
                    monitor.notifyAll();
                    return;
                }
                System.out.println((parity == 1 ? "奇数线程" : "偶数线程") + "：" + next);
                output.add(next++); // 断点：共享计数和输出在同一把锁内更新。
                monitor.notifyAll();
            }
        }
    }
}
