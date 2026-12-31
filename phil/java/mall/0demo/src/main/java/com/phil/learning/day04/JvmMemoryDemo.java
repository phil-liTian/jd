package com.phil.learning.day04;

import java.lang.management.ManagementFactory;
import java.lang.management.MemoryUsage;

/** 用管理接口观察内存；这里的数值是运行时观测，不是固定对象大小。 */
public class JvmMemoryDemo {
    private static final String APPLICATION = "Java学习工程";

    public static void main(String[] args) {
        System.out.println("\n=== Day4 JVM 内存分区 ===");
        byte[] payload = new byte[1024]; // 局部变量保存引用，数组对象在通常的解释模型中位于堆。
        inspect(payload, 7); // 每次方法调用有独立栈帧；JIT 可能内联方法或优化分配。
        MemoryUsage heap = ManagementFactory.getMemoryMXBean().getHeapMemoryUsage();
        MemoryUsage nonHeap = ManagementFactory.getMemoryMXBean().getNonHeapMemoryUsage();
        System.out.println("堆 used/committed/max：" + heap);
        System.out.println("非堆 used/committed/max：" + nonHeap);
        ManagementFactory.getMemoryPoolMXBeans().forEach(pool ->
                System.out.println("内存池：" + pool.getName() + "，used=" + pool.getUsage().getUsed()));
        System.out.println("每线程：虚拟机栈、程序计数器、本地方法栈；共享：堆、方法区。");
        System.out.println("HotSpot17 用元空间保存类元数据；非堆指标不等同于整个方法区或所有本地内存。");
    }

    private static void inspect(byte[] bytes, int localNumber) {
        // 断点：在调用栈看 main -> inspect，在 Variables 看两个栈帧各自的局部变量。
        System.out.println(APPLICATION + "：数组长度=" + bytes.length + "，局部数字=" + localNumber);
    }
}
