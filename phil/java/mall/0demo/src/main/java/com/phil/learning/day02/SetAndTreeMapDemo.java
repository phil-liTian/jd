package com.phil.learning.day02;

import com.phil.learning.day01.User;
import java.util.Comparator;
import java.util.HashSet;
import java.util.Set;
import java.util.TreeMap;

/** HashSet 去重承接 Day1 的 User；TreeMap 按 key 排序并提供范围查询。 */
public class SetAndTreeMapDemo {

    public static void main(String[] args) {
        System.out.println("\n=== 04 HashSet 与 TreeMap ===");
        Set<User> users = new HashSet<>();
        users.add(new User(1L, "张三"));
        boolean added = users.add(new User(1L, "新昵称")); // 断点：进入 User.hashCode / equals
        users.add(new User(2L, "李四"));
        System.out.println("相同 id 再次加入：" + added + "，HashSet 大小：" + users.size());
        System.out.println("HashSet 不保证迭代顺序：" + users);

        TreeMap<Integer, String> scores = new TreeMap<>();
        scores.put(90, "优秀");
        scores.put(60, "及格");
        scores.put(80, "良好");
        System.out.println("按 key 自然排序：" + scores);
        System.out.println("firstKey / lastKey：" + scores.firstKey() + " / " + scores.lastKey());
        System.out.println("floorEntry(85) / ceilingEntry(85)：" + scores.floorEntry(85) + " / " + scores.ceilingEntry(85));
        System.out.println("范围 [60, 90)：" + scores.subMap(60, true, 90, false));
        // subMap 是原 Map 的视图，修改视图也会修改原 Map。
        scores.subMap(60, true, 90, false).put(70, "中等");
        System.out.println("通过范围视图加入 70 后：" + scores);

        TreeMap<String, Integer> byLength = new TreeMap<>(Comparator.comparingInt(String::length));
        byLength.put("Java", 1);
        Integer previous = byLength.put("Go!!", 2); // 长度相同，比较器返回 0，视为同一 key
        System.out.println("只按长度比较会覆盖：旧值=" + previous + "，size=" + byLength.size());
        TreeMap<String, Integer> consistent = new TreeMap<>(
                Comparator.comparingInt(String::length).thenComparing(Comparator.naturalOrder()));
        consistent.put("Java", 1);
        consistent.put("Go!!", 2);
        System.out.println("增加字典序比较后：" + consistent);
        if (users.size() != 2 || byLength.size() != 1 || consistent.size() != 2) {
            throw new IllegalStateException("集合去重或排序示例结果不正确");
        }
    }
}
