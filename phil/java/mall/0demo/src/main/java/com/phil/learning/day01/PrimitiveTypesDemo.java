package com.phil.learning.day01;

import java.math.BigDecimal;
import java.util.Arrays;

/** 基本类型、引用类型、默认值、类型转换和数值运算。 */
public class PrimitiveTypesDemo {
    // 成员变量会自动初始化；局部变量必须先赋值才能使用。
    private int defaultInt;
    private boolean defaultBoolean;
    private String defaultReference;

    public static void main(String[] args) {
        System.out.println("\n=== 01 基本类型与引用类型 ===");
        showEightTypes();
        showDefaults();
        showConversions();
        showReferences();
    }

    private static void showEightTypes() {
        // 断点：逐行执行，观察 IDEA Variables 中的类型和值。
        byte byteValue = 127;                 // 8 位有符号整数
        short shortValue = 32_767;            // 16 位有符号整数
        int intValue = 2_147_483_647;          // 32 位有符号整数
        long longValue = 3_000_000_000L;       // 64 位整数，L 表示 long 字面量
        float floatValue = 3.14F;             // 32 位浮点数，F 表示 float 字面量
        double doubleValue = 3.14;            // 64 位浮点数，浮点字面量默认是 double
        char charValue = '中';                // 一个 16 位 UTF-16 代码单元
        boolean booleanValue = true;         // true 或 false，不能用 0/1 赋值

        System.out.printf("byte=%d, short=%d, int=%d, long=%d%n",
                byteValue, shortValue, intValue, longValue);
        System.out.printf("float=%s, double=%s, char=%s, boolean=%s%n",
                floatValue, doubleValue, charValue, booleanValue);
        // 一个 char 不一定能表示一个完整字符，例如某些 emoji 需要两个 char。
        System.out.println("emoji 的 UTF-16 长度：" + "😀".length()); // 2
    }

    private static void showDefaults() {
        PrimitiveTypesDemo demo = new PrimitiveTypesDemo();
        int[] numbers = new int[3];
        System.out.printf("成员默认值：int=%d, boolean=%s, String=%s%n",
                demo.defaultInt, demo.defaultBoolean, demo.defaultReference);
        System.out.println("数组元素默认值：" + Arrays.toString(numbers));
        // int local;
        // System.out.println(local); // 取消注释会编译失败：局部变量尚未初始化。
    }

    private static void showConversions() {
        int count = 100;
        long widened = count;                // 自动拓宽：int -> long
        double price = 19.99;
        int truncated = (int) price;          // 强制转换：丢弃小数部分，得到 19
        byte wrapped = (byte) 128;            // 超出 byte 范围，结果为 -128
        int overflow = Integer.MAX_VALUE + 1; // 整数溢出不会自动抛异常
        double integerDivision = 5 / 2;       // 先做整数除法，再赋值，结果为 2.0
        double decimalDivision = 5 / 2.0;     // 结果为 2.5
        System.out.printf("拓宽=%d, 截断=%d, 窄化=%d, 溢出=%d%n",
                widened, truncated, wrapped, overflow);
        System.out.printf("5 / 2=%s, 5 / 2.0=%s%n", integerDivision, decimalDivision);
        System.out.println("double 的 0.1 + 0.2：" + (0.1 + 0.2));
        // 从十进制字符串构造，避免把 double 的近似值带入 BigDecimal。
        BigDecimal exact = new BigDecimal("0.1").add(new BigDecimal("0.2"));
        System.out.println("BigDecimal 的 0.1 + 0.2：" + exact); // 0.3
    }

    private static void showReferences() {
        int first = 10;
        int copied = first;
        copied = 20;                          // 改 copied 不会改变 first
        int[] original = {10};
        int[] alias = original;              // 两个变量引用同一个数组对象
        alias[0] = 20;                        // 断点：观察 original[0] 也变成 20
        System.out.printf("基本类型复制：first=%d, copied=%d%n", first, copied);
        System.out.println("引用复制：original[0]=" + original[0]);
    }
}
