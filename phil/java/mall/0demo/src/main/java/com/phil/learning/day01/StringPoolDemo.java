package com.phil.learning.day01;

/** 字符串常量池、编译期常量折叠、intern 和不可变性。 */
public class StringPoolDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 03 String 常量池与 == / equals ===");
        String literal = "java";
        String sameLiteral = "java";
        String newObject = new String("java"); // 显式创建不同的 String 对象
        String folded = "ja" + "va";           // 编译期已折叠成 "java"
        String prefix = "ja";
        String runtime = prefix + "va";       // prefix 不是常量变量，运行期拼接
        final String constantPrefix = "ja";
        String constantJoined = constantPrefix + "va"; // 编译期常量表达式
        String interned = newObject.intern(); // 返回池中内容相同字符串的规范引用

        // 断点：先预测各比较结果，再逐行运行。
        System.out.println("相同字面量 ==：" + (literal == sameLiteral)); // true
        System.out.println("字面量与 new String ==：" + (literal == newObject)); // false
        System.out.println("字面量与 new String equals：" + literal.equals(newObject)); // true
        System.out.println("编译期拼接 ==：" + (literal == folded)); // true
        System.out.println("运行期拼接 ==：" + (literal == runtime)); // false
        System.out.println("final 常量拼接 ==：" + (literal == constantJoined)); // true
        System.out.println("intern 后 ==：" + (literal == interned)); // true

        String original = "hello";
        String upper = original.toUpperCase();
        System.out.printf("String 不可变：original=%s, upper=%s%n", original, upper);
        String nullable = null;
        System.out.println("常量放左侧安全比较：" + "java".equals(nullable)); // false
    }
}
