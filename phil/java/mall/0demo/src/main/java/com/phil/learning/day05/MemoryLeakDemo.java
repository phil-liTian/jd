package com.phil.learning.day05;

import java.util.HashMap;
import java.util.Map;

/** 静态缓存保留已不需要的数据：对象仍然可达，GC 无法替业务决定删除。 */
public class MemoryLeakDemo {
    private static final Map<String, byte[]> CACHE = new HashMap<>();

    public static void main(String[] args) throws InterruptedException {
        System.out.println("\n=== Day5 有界内存泄漏演示 ===");
        CACHE.clear();
        for (int i = 0; i < 8; i++) {
            CACHE.put("已结束的请求-" + i, new byte[256 * 1024]);
        }
        System.out.println("业务请求已经结束，静态缓存仍保留 " + CACHE.size() + " 个数组，合计 2 MiB。");
        System.out.println("保留链：类的静态字段 CACHE -> HashMap 节点 -> byte[]。");
        if (args.length > 0 && args[0].equals("observe")) {
            long pid = ProcessHandle.current().pid();
            System.out.println("保持缓存 20 秒。可执行：jcmd " + pid + " GC.heap_dump target/day05-leak.hprof");
            Thread.sleep(20_000);
        }
        CACHE.clear(); // 修复示意：及时移除引用；实际缓存还应有容量上限与过期策略。
        System.out.println("清理后缓存 size=" + CACHE.size() + "，对象变为可回收；不等于已经立即释放内存。");
    }
}
