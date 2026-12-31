package com.phil.learning.day01;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/** 八种包装类、装箱/拆箱、缓存、字符串转换与 null 陷阱。 */
public class WrapperDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 02 包装类与装箱拆箱 ===");
        // byte/short/int/long/float/double/char/boolean 对应：
        // Byte/Short/Integer/Long/Float/Double/Character/Boolean。
        int primitive = 42;
        Integer boxed = primitive;           // 自动装箱，相当于 Integer.valueOf(primitive)
        int unboxed = boxed;                 // 自动拆箱，相当于 boxed.intValue()
        Integer explicitBox = Integer.valueOf(42);
        int explicitUnbox = explicitBox.intValue();
        System.out.printf("装箱=%s, 拆箱=%d, 显式拆箱=%d%n", boxed, unboxed, explicitUnbox);

        List<Integer> scores = new ArrayList<>(); // 泛型不能写 List<int>
        scores.add(90);                       // 自动装箱
        int score = scores.get(0);            // 自动拆箱
        System.out.println("集合里的分数：" + score);

        Integer smallA = 127;
        Integer smallB = 127;
        Integer largeA = 128;
        Integer largeB = 128;
        // 断点：比较这四个变量。Integer.valueOf 至少缓存 [-128, 127]。
        System.out.println("127 装箱后 ==：" + (smallA == smallB)); // true
        // 默认 JDK 17 下是 false；JVM 可以扩大 Integer 缓存上限，不要依赖这个结果。
        System.out.println("128 装箱后 ==（受缓存配置影响）：" + (largeA == largeB));
        System.out.println("128 装箱后 equals：" + largeA.equals(largeB)); // true
        System.out.println("Integer 和 int 的 == 会拆箱：" + (largeA == 128)); // true
        System.out.println("Integer.equals(Long)：" + Integer.valueOf(1).equals(Long.valueOf(1))); // false

        int parsed = Integer.parseInt("123");         // 返回 int
        Integer parsedWrapper = Integer.valueOf("123"); // 返回 Integer
        String text = Integer.toString(parsed);
        System.out.printf("parseInt=%d, valueOf=%s, toString=%s%n", parsed, parsedWrapper, text);

        Integer missing = null;              // 包装类可以为 null，基本类型不可以
        System.out.println("null 安全比较：" + Objects.equals(missing, boxed)); // false
        try {
            int unsafe = missing;            // 断点：F7 进入或观察这一行的自动拆箱
            System.out.println(unsafe);
        } catch (NullPointerException e) {
            System.out.println("已捕获预期异常：null 包装类拆箱产生 NullPointerException");
        }
        int fallback = missing == null ? 0 : missing;
        System.out.println("拆箱前处理 null：" + fallback);
    }
}
