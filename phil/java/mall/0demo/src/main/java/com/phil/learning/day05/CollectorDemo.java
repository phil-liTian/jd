package com.phil.learning.day05;

import java.lang.management.ManagementFactory;

/** 展示实际运行的收集器，不把默认值当作所有平台配置的保证。 */
public class CollectorDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day5 GC 收集器 ===");
        ManagementFactory.getGarbageCollectorMXBeans().forEach(bean ->
                System.out.println(bean.getName() + "：回收次数=" + bean.getCollectionCount()));
        System.out.println("G1：把堆划为多个 Region；年轻代回收和混合回收都可能暂停应用线程。");
        System.out.println("并发标记不等于全程无暂停；暂停目标也不是硬实时保证。");
        System.out.println("CMS 是历史收集器，JDK14 已移除，不能在本工程 JDK17 中启用。");
        System.out.println("用 -Xlog:gc* 观察实际事件，不只根据 Minor/Full 两个名称判断所有收集器行为。");
    }
}
