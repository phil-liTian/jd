package oop;

/**
 * 接口：定义能力契约
 * 接口中字段默认 public static final（常量）
 * 接口中方法默认 public abstract
 */
public interface Swimmable {
    int MAX_DEPTH = 100;    // 隐含 public static final

    void swim();            // 隐含 public abstract

    // Java 8+ default 方法：接口可以有默认实现
    default void floatOnWater() {
        System.out.println("漂浮在水面");
    }
}
