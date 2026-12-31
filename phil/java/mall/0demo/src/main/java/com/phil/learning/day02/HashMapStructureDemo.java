package com.phil.learning.day02;

import java.util.HashMap;
import java.util.Map;

/** JDK17 HashMap 的结构调试：不通过反射读取私有字段，在 IDEA 中观察 table。 */
public class HashMapStructureDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 03 HashMap 哈希冲突、扩容与树化 ===");
        demonstrateResize();
        demonstrateCollisions();
        demonstrateMutableKey();
    }

    private static void demonstrateResize() {
        Map<Integer, String> map = new HashMap<>(); // 此时 table 尚未分配
        for (int i = 1; i <= 13; i++) {
            map.put(i, "value-" + i); // 断点：首次 put 分配长度 16；第 13 次 put 扩为 32
        }
        System.out.println("默认 Map 插入 13 个元素，size=" + map.size());
        System.out.println("在调试器观察 table.length / threshold：16/12 -> 32/24。");
        System.out.println("覆盖旧 key 返回旧值：" + map.put(1, "updated") + "，size=" + map.size());
        map.put(null, "允许 null key");
        map.put(99, null);
        System.out.println("null 值与缺失 key 的 get 都为 null：" + map.get(99) + " / " + map.get(100));
        System.out.println("containsKey 区分是否存在：" + map.containsKey(99) + " / " + map.containsKey(100));

        int hash = spread(65);
        System.out.println("哈希扰动 65 ^ (65 >>> 16)=" + hash);
        System.out.println("扩容 16 -> 32 时，65 的桶索引：" + ((16 - 1) & hash) + " -> " + ((32 - 1) & hash));
        int movedHash = spread(17);
        System.out.println("17 的桶索引：" + ((16 - 1) & movedHash) + " -> " + ((32 - 1) & movedHash));
        System.out.println("扩容按 hash & oldCapacity 分流：保留原桶或移动到原桶 + oldCapacity。");
    }

    private static int spread(int hashCode) {
        return hashCode ^ (hashCode >>> 16);
    }

    private static void demonstrateCollisions() {
        Map<String, Integer> strings = new HashMap<>();
        strings.put("Aa", 1);
        strings.put("BB", 2);
        System.out.println("Aa/BB hashCode：" + "Aa".hashCode() + " / " + "BB".hashCode());
        System.out.println("哈希冲突仍可分别读取：" + strings.get("Aa") + " / " + strings.get("BB"));

        Map<CollisionKey, Integer> tree = new HashMap<>(64);
        Map<CollisionKey, Integer> small = new HashMap<>();
        for (int i = 1; i <= 9; i++) {
            CollisionKey key = new CollisionKey(i);
            tree.put(key, i); // 断点：第 9 次插入后 table[1] 是 TreeNode
            small.put(key, i); // 第 9 次插入触发树化检查，但容量不足 64，优先扩容
        }
        // 断点：tree.table[1] 为红黑树；small.table 长度 32，该桶仍为链表。
        System.out.println("容量 64 的冲突 Map：" + tree.size() + " 个不同 key，预期已树化。");
        System.out.println("默认容量的冲突 Map：" + small.size() + " 个不同 key，预期优先扩容。");
        for (int i = 1; i <= 9; i++) {
            if (!Integer.valueOf(i).equals(tree.get(new CollisionKey(i)))
                    || !Integer.valueOf(i).equals(small.get(new CollisionKey(i)))) {
                throw new IllegalStateException("碰撞 key 读取失败：" + i);
            }
        }
    }

    private static void demonstrateMutableKey() {
        Map<MutableKey, String> map = new HashMap<>();
        MutableKey key = new MutableKey(1);
        map.put(key, "用户 1");
        key.id = 2; // 反例：参与 hashCode/equals 的字段变化，查找会跑到另一个桶
        System.out.println("修改 key 后：size=" + map.size() + "，get(key)=" + map.get(key));
        key.id = 1;
        System.out.println("恢复 key 后：" + map.get(key));
    }

    private record CollisionKey(int id) implements Comparable<CollisionKey> {
        @Override
        public int hashCode() {
            return 1; // 教学专用：让所有 key 碰撞；equals 仍按 id 比较
        }

        @Override
        public int compareTo(CollisionKey other) {
            return Integer.compare(id, other.id);
        }
    }

    private static class MutableKey {
        private int id;

        private MutableKey(int id) {
            this.id = id;
        }

        @Override
        public int hashCode() {
            return id;
        }

        @Override
        public boolean equals(Object other) {
            return other instanceof MutableKey key && id == key.id;
        }
    }
}
