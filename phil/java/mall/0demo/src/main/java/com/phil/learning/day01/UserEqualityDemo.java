package com.phil.learning.day01;

import java.util.HashSet;
import java.util.Set;

/** == 比较对象引用，equals 根据类的实现比较；默认 Object.equals 也是引用比较。 */
public class UserEqualityDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 04 User 与 equals / hashCode / toString ===");
        User first = new User(1L, "张三");
        User alias = first;
        User sameId = new User(1L, "张三的新昵称");
        User third = new User(1L, "张三的第三个昵称");
        User differentId = new User(2L, "张三");
        System.out.println("toString：" + first);
        System.out.println("同一对象 ==：" + (first == alias)); // true
        System.out.println("不同对象 ==：" + (first == sameId)); // false
        System.out.println("相同 id equals：" + first.equals(sameId)); // true
        System.out.println("不同 id equals：" + first.equals(differentId)); // false
        System.out.println("自反性：" + first.equals(first)); // true
        System.out.println("对称性：" + (first.equals(sameId) && sameId.equals(first))); // true
        System.out.println("传递性：" + (first.equals(sameId) && sameId.equals(third) && first.equals(third))); // true
        System.out.println("连续比较一致：" + (first.equals(sameId) == first.equals(sameId))); // true
        System.out.println("与 null 比较：" + first.equals(null)); // false
        System.out.println("与其他类型比较：" + first.equals("1")); // false
        System.out.println("相等对象 hashCode 相同：" + (first.hashCode() == sameId.hashCode())); // true

        Set<User> users = new HashSet<>();
        users.add(first);
        boolean duplicateAdded = users.add(sameId); // 断点：F7 观察 hashCode 和 equals 的调用
        users.add(differentId);
        System.out.println("相同 id 再次加入成功：" + duplicateAdded); // false
        System.out.println("HashSet 去重后大小：" + users.size()); // 2

        // 反例：hashCode 相同不保证 equals 为 true。
        String collisionA = "Aa";
        String collisionB = "BB";
        System.out.println("collisionA.hashCode(): " + collisionA.hashCode());
        System.out.println("collisionB.hashCode(): " + collisionB.hashCode());
        System.out.println("不同字符串 hashCode 相同：" + (collisionA.hashCode() == collisionB.hashCode())); // true
        System.out.println("碰撞字符串 equals：" + collisionA.equals(collisionB)); // false
    }
}
