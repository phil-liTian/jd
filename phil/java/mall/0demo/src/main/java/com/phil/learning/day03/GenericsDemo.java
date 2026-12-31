package com.phil.learning.day03;

import java.util.ArrayList;
import java.util.List;

/** 泛型在编译期约束类型；通配符描述可接收的类型范围。 */
public class GenericsDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day3 泛型与类型擦除 ===");
        Box<String> box = new Box<>("Java");
        System.out.println("Box<String>.get()：" + box.get());
        // box.set(123); // 编译错误：String 容器不能写入 Integer。
        // List<Number> list = new ArrayList<Integer>(); // 泛型不具有这种继承关系。
        List<Integer> integers = List.of(1, 2, 3);
        System.out.println("? extends Number 读取求和：" + sum(integers));
        List<Number> destination = new ArrayList<>();
        addIntegers(destination);
        System.out.println("? super Integer 写入：" + destination);
        List<String> strings = new ArrayList<>();
        List<Integer> numbers = new ArrayList<>();
        System.out.println("不同类型参数的运行时 Class 相同：" + (strings.getClass() == numbers.getClass()));
        System.out.println("无界 T 擦除后 get 的返回类型：" + Box.class.getDeclaredMethod("get").getReturnType());
        System.out.println("泛型签名仍可保留在元数据中：" + Box.class.getDeclaredField("value").getGenericType());
    }

    private static double sum(List<? extends Number> values) {
        double total = 0;
        for (Number value : values) total += value.doubleValue();
        // values.add(1); // 编译错误：具体元素类型可能是 Double，不能安全写入 Integer。
        return total;
    }

    private static void addIntegers(List<? super Integer> values) {
        values.add(10);
        values.add(20);
        Object first = values.get(0); // 读取只能保证 Object；容器也可能是 List<Object>。
        System.out.println("super 通配符读取：" + first);
    }

    public static class Box<T> {
        private T value;
        public Box(T value) { this.value = value; }
        public T get() { return value; }
        public void set(T value) { this.value = value; }
    }
}
