/**
 * 示例1：8大基本数据类型、包装类、自动装箱/拆箱
 */
public class A_PrimitiveTypes {
    public static void main(String[] args) {

        // ─────────────────────────────────────────
        // 1. 8大基本数据类型
        // ─────────────────────────────────────────
        byte   b  = 127;           // 1字节，范围 -128 ~ 127
        short  s  = 32767;         // 2字节
        int    i  = 2_147_483_647; // 4字节（下划线仅增加可读性）
        long   l  = 9_999_999_999L;// 8字节，字面量加 L
        float  f  = 3.14f;         // 4字节单精度，字面量加 f
        double d  = 3.141592653589;// 8字节双精度（默认浮点类型）
        char   c  = 'A';           // 2字节，Unicode 字符
        boolean flag = true;       // 1bit 逻辑值

        System.out.println("byte   : " + b);
        System.out.println("short  : " + s);
        System.out.println("int    : " + i);
        System.out.println("long   : " + l);
        System.out.println("float  : " + f);
        System.out.println("double : " + d);
        System.out.println("char   : " + c + "  (Unicode=" + (int) c + ")");
        System.out.println("boolean: " + flag);

        // ─────────────────────────────────────────
        // 2. 包装类（Wrapper Class）
        // ─────────────────────────────────────────
        Integer wi = Integer.valueOf(42);       // 显式装箱
        Double  wd = Double.valueOf(3.14);
        Boolean wb = Boolean.valueOf(false);

        // 包装类提供的常用工具方法
        System.out.println("\n--- 包装类工具方法 ---");
        System.out.println("Integer最大值: " + Integer.MAX_VALUE);
        System.out.println("Integer最小值: " + Integer.MIN_VALUE);
        System.out.println("二进制: " + Integer.toBinaryString(255));  // 11111111
        System.out.println("十六进制: " + Integer.toHexString(255));    // ff
        System.out.println("字符串转int: " + Integer.parseInt("100"));
        System.out.println("Double.isNaN: " + Double.isNaN(0.0 / 0.0));

        // ─────────────────────────────────────────
        // 3. 自动装箱（Autoboxing）与自动拆箱（Unboxing）
        // ─────────────────────────────────────────
        System.out.println("\n--- 自动装箱/拆箱 ---");

        // 自动装箱：基本类型 → 包装类（编译器自动调用 Integer.valueOf）
        Integer autoBoxed = 100;
        System.out.println("自动装箱: " + autoBoxed);

        // 自动拆箱：包装类 → 基本类型（编译器自动调用 intValue）
        int autoUnboxed = autoBoxed;
        System.out.println("自动拆箱: " + autoUnboxed);

        // 拆箱参与运算
        Integer a = 10;
        Integer bVal = 20;
        int sum = a + bVal;  // 先拆箱再相加
        System.out.println("拆箱后相加: " + sum);

        // ⚠️ Integer 缓存陷阱：-128~127 的整数值使用同一对象
        Integer x = 127;
        Integer y = 127;
        Integer p = 128;
        Integer q = 128;
        System.out.println("\n--- Integer 缓存陷阱 ---");
        System.out.println("127 == 127 : " + (x == y));    // true（同一对象）
        System.out.println("128 == 128 : " + (p == q));    // false（不同对象）
        System.out.println("128 equals : " + p.equals(q)); // true（值相等）

        // ⚠️ 拆箱时 null 会导致 NullPointerException
        Integer nullInt = null;
        try {
            int bad = nullInt; // 拆箱 null → NullPointerException
        } catch (NullPointerException e) {
            System.out.println("\n拆箱 null 引发 NullPointerException（已捕获）");
        }
    }
}
