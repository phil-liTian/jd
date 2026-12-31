package com.phil.learning.day04;

import java.lang.management.ManagementFactory;

/** 分配短命对象制造回收压力。用 -Xms32m -Xmx32m -Xlog:gc 观察年轻代回收。 */
public class GcAllocationDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day4 短命对象与 GC ===");
        byte[][] recent = new byte[8][]; // 最多保留约 2 MiB，其余数组逐渐不可达。
        long before = collectionCount();
        for (int i = 0; i < 400; i++) {
            byte[] bytes = new byte[256 * 1024];
            bytes[0] = (byte) i;
            recent[i % recent.length] = bytes; // 断点：旧引用被替换，数组变为可回收对象。
        }
        int checksum = 0;
        for (byte[] bytes : recent) checksum += bytes[0];
        System.out.println("累计分配约 100 MiB，最后只保留约 2 MiB，校验和=" + checksum);
        System.out.println("观测到的 GC 次数增量：" + (collectionCount() - before));
        System.out.println("默认大堆可能尚未回收；小堆配合 GC 日志更容易观察，未调用 System.gc。");
    }

    private static long collectionCount() {
        return ManagementFactory.getGarbageCollectorMXBeans().stream()
                .mapToLong(bean -> Math.max(0, bean.getCollectionCount())).sum();
    }
}
