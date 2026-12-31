package com.phil.learning.day02;

import java.util.ArrayList;
import java.util.ConcurrentModificationException;
import java.util.Iterator;
import java.util.LinkedList;
import java.util.List;
import java.util.ListIterator;

/** 同一套 List 接口，两种底层结构。优先观察操作过程，耗时只作本地演示。 */
public class ListComparisonDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 01 ArrayList 与 LinkedList ===");
        demonstrateCrud("ArrayList", new ArrayList<>());
        demonstrateCrud("LinkedList", new LinkedList<>());
        demonstrateGrowth();
        demonstrateRemoval();
        demonstrateIteration();
        demonstrateTiming();
    }

    private static void demonstrateCrud(String name, List<String> list) {
        list.add("Java");
        list.add("MySQL");
        list.add(1, "Redis"); // 断点：ArrayList 移动数组；LinkedList 先定位节点，再修改链接
        System.out.println(name + " 插入后：" + list);
        System.out.println("get(1)：" + list.get(1));
        String previous = list.set(1, "Spring");
        System.out.println("set 返回旧值：" + previous + "，更新后：" + list);
        String removed = list.remove(0);
        System.out.println("remove 返回旧值：" + removed + "，删除后：" + list);
    }

    private static void demonstrateGrowth() {
        ArrayList<Integer> growing = new ArrayList<>(); // 默认构造时使用共享空数组
        for (int i = 0; i < 11; i++) {
            growing.add(i); // 断点：第一次 add 容量 10；第 11 次 add 容量 15
        }
        growing.ensureCapacity(30); // 可以提前预留容量，减少后续扩容和复制
        growing.trimToSize(); // 断点：elementData.length 变为 size，即 11
        System.out.println("ArrayList 扩容示例：size=" + growing.size()
                + "，在调试器观察 elementData.length：0 -> 10 -> 15 -> 30 -> 11。");
    }

    private static void demonstrateRemoval() {
        List<Integer> numbers = new ArrayList<>(List.of(10, 20, 30));
        numbers.remove(1); // int 参数：删除索引 1，即 20
        numbers.remove(Integer.valueOf(10)); // Object 参数：删除值 10
        System.out.println("remove(index) / remove(value)：" + numbers); // [30]
    }

    private static void demonstrateIteration() {
        List<String> unsafe = new ArrayList<>(List.of("Java", "Redis", "MySQL"));
        Iterator<String> iterator = unsafe.iterator();
        unsafe.add("Spring"); // 结构发生修改，iterator 的 expectedModCount 未同步
        try {
            iterator.next(); // 断点：进入 checkForComodification
        } catch (ConcurrentModificationException e) {
            System.out.println("直接改集合后继续使用旧迭代器：" + e.getClass().getSimpleName());
        }

        List<String> safe = new ArrayList<>(List.of("Java", "Redis", "MySQL"));
        Iterator<String> safeIterator = safe.iterator();

        while (safeIterator.hasNext()) {
            System.out.println("a=====> " + safeIterator.next() );
        }
        while (safeIterator.hasNext()) {
            if (safeIterator.next().equals("Redis")) {
                safeIterator.remove();
            }
        }
        System.out.println("通过 Iterator.remove 删除：" + safe);

        LinkedList<String> linked = new LinkedList<>(safe);
        ListIterator<String> cursor = linked.listIterator(1); // 定位本身需要遍历
        cursor.add("Spring"); // 已有游标位置，插入只修改相邻链接
        linked.addFirst("开始");
        linked.addLast("结束");
        System.out.println("游标插入及双端操作：" + linked);
        System.out.println("removeFirst / removeLast：" + linked.removeFirst() + " / " + linked.removeLast());
    }

    private static void demonstrateTiming() {
        int size = 5_000;
        List<Integer> array = new ArrayList<>(size);
        List<Integer> linked = new LinkedList<>();
        for (int i = 0; i < size; i++) {
            array.add(i);
            linked.add(i);
        }
        // 不比较单次纳秒耗时；多个元素访问更容易看出 LinkedList 按索引遍历的代价。
        measureAccess("ArrayList", array);
        measureAccess("LinkedList", linked);
        System.out.println("耗时受 JIT、GC、运行顺序影响；这是调试示例，不能作为严谨基准。");
    }

    private static void measureAccess(String name, List<Integer> list) {
        long start = System.nanoTime();
        long indexedSum = 0;
        for (int i = 0; i < list.size(); i++) {
            indexedSum += list.get(i);
        }
        long indexedNanos = System.nanoTime() - start;
        start = System.nanoTime();
        long iteratorSum = 0;
        for (int value : list) {
            iteratorSum += value;
        }
        long iteratorNanos = System.nanoTime() - start;
        if (indexedSum != iteratorSum || indexedSum != 12_497_500L) {
            throw new IllegalStateException("遍历结果不正确");
        }
        System.out.printf("%s：索引遍历 %.3f ms，迭代遍历 %.3f ms，校验和 %d%n",
                name, indexedNanos / 1_000_000.0, iteratorNanos / 1_000_000.0, indexedSum);
    }
}
