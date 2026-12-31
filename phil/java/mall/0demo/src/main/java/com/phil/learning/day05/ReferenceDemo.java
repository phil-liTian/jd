package com.phil.learning.day05;

import java.lang.ref.ReferenceQueue;
import java.lang.ref.WeakReference;

/** 强引用和弱引用；System.gc 是请求，不能承诺弱引用在某一时刻必定清除。 */
public class ReferenceDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day5 可达性与弱引用 ===");
        ReferenceQueue<Object> queue = new ReferenceQueue<>();
        Object strong = new Object();
        WeakReference<Object> weak = new WeakReference<>(strong, queue);
        System.out.println("存在强引用时 weak.get 与 strong 相同：" + (weak.get() == strong));
        strong = null; // 去掉这条强引用后，仅剩弱引用，不再阻止对象被回收。
        System.gc(); // 仅用于观察，JVM 可忽略或延后处理这个请求。
        System.out.println("当前弱引用是否已清除：" + (weak.get() == null));
        System.out.println("引用队列当前是否收到通知：" + (queue.poll() != null));
        System.out.println("清除与入队时机可能不同；两项结果都不能当作业务同步信号。");
        System.out.println("GC 按从根的可达性分析；互相引用但从根不可达的环也能被回收。");
    }
}
