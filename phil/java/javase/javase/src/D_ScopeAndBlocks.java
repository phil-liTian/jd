/**
 * 示例4：代码块、局部变量、成员变量的作用域
 */
public class D_ScopeAndBlocks {

    // ─────────────────────────────────────────
    // 成员变量（实例变量）：属于对象，整个类可见
    // 有默认值（int→0, String→null, boolean→false）
    // ─────────────────────────────────────────
    String name;        // 默认 null
    int    age;         // 默认 0
    double balance = 100.0; // 可在声明时初始化

    // 静态变量（类变量）：属于类，所有对象共享
    static int objectCount = 0;

    // ─────────────────────────────────────────
    // 实例初始化块：每次创建对象时执行，在构造器之前
    // ─────────────────────────────────────────
    {
        objectCount++;
        System.out.println("【实例初始化块】第 " + objectCount + " 个对象被创建");
    }

    // ─────────────────────────────────────────
    // 静态初始化块：类加载时执行一次，最先执行
    // ─────────────────────────────────────────
    static {
        System.out.println("【静态初始化块】类加载，只执行一次");
    }

    // ─────────────────────────────────────────
    // 构造器
    // ─────────────────────────────────────────
    D_ScopeAndBlocks(String name, int age) {
        // 局部变量（形参 name/age）与成员变量同名时，用 this 区分
        this.name = name;
        this.age  = age;
        System.out.println("【构造器】name=" + name + ", age=" + age);
    }

    // ─────────────────────────────────────────
    // 成员方法：局部变量 vs 成员变量
    // ─────────────────────────────────────────
    void showScope() {
        // 局部变量：方法内声明，无默认值，必须先初始化才能使用
        int localVar = 42;  // ✅ 有初始化
        // int badVar;       // 声明但未初始化
        // System.out.println(badVar); // ❌ 编译错误

        System.out.println("局部变量 localVar=" + localVar);
        System.out.println("成员变量 name=" + name + ", age=" + age);

        // 局部变量遮蔽（shadowing）
        String name = "局部name"; // 与成员变量同名，在此方法内遮蔽成员变量
        System.out.println("局部 name=" + name);          // 局部name
        System.out.println("成员 this.name=" + this.name); // 成员name
    }// 演示块作用域：普通代码块 {} 限制变量作用域
    void blockScope() {
        System.out.println("\n--- 块作用域 ---");

        int x = 1;

        { // 块开始
            int y = 2; // y 只在此块内有效
            x = 10;    // x 在外部定义，块内可见可修改
            System.out.println("块内: x=" + x + ", y=" + y);
        } // 块结束，y 生命周期结束

        // System.out.println(y); // ❌ 编译错误：y 超出作用域
        System.out.println("块外: x=" + x); // x=10（被块内修改）

        // 注意：Java 不允许局部变量在嵌套块中重复声明（与C不同）
        // int x = 99; // ❌ 编译错误：x 已在外部声明
    }

    // 演示 for 循环中变量的作用域
    void loopScope() {
        System.out.println("\n--- 循环变量作用域 ---");
        for (int i = 0; i < 3; i++) {
            int loopLocal = i * 10; // 每次循环都是新的局部变量
            System.out.println("i=" + i + ", loopLocal=" + loopLocal);
        }
        // System.out.println(i); // ❌ i 超出 for 循环作用域

        // 两个独立 for 循环可以用相同的变量名
        for (int i = 0; i < 2; i++) { System.out.print("第二个for: i=" + i + " "); }
        System.out.println();
    }

    // ─────────────────────────────────────────
    // main 方法：静态上下文
    // ─────────────────────────────────────────
    public static void main(String[] args) {
        System.out.println("=== 创建第一个对象 ===");
        D_ScopeAndBlocks obj1 = new D_ScopeAndBlocks("Alice", 25);

        System.out.println("\n=== 创建第二个对象 ===");
        D_ScopeAndBlocks obj2 = new D_ScopeAndBlocks("Bob", 30);

        System.out.println("\n静态变量 objectCount=" + D_ScopeAndBlocks.objectCount); // 2

        System.out.println("\n=== 作用域演示 ===");
        obj1.showScope();

        obj1.blockScope();
        obj1.loopScope();

        // ─────────────────────────────────────────
        // 成员变量各自独立
        // ─────────────────────────────────────────
        System.out.println("\n=== 成员变量独立性 ===");
        System.out.println("obj1.name=" + obj1.name + ", obj2.name=" + obj2.name);
        obj1.balance += 50;
        System.out.println("obj1.balance=" + obj1.balance + ", obj2.balance=" + obj2.balance);

        // ─────────────────────────────────────────
        // 静态变量共享
        // ─────────────────────────────────────────
        System.out.println("\n=== 静态变量共享 ===");
        System.out.println("修改前 objectCount=" + objectCount);
        objectCount = 999; // 静态变量，通过类名或直接访问都可以
        System.out.println("obj1 看到的 objectCount=" + obj1.objectCount); // 999
        System.out.println("obj2 看到的 objectCount=" + obj2.objectCount); // 999（共享）
    }
}
