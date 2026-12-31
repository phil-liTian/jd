package oop;

/**
 * 抽象类：四大特性之抽象 + 封装示范
 * 访问修饰符对比：
 *   private   - 仅本类可访问
 *   protected - 本类 + 同包 + 子类
 *   public    - 任意
 *   default   - 本类 + 同包（无修饰符）
 */
public abstract class Animal {

    // ---- 封装：字段私有，通过 get/set 暴露 ----
    private String name;        // private：外部不能直接访问
    protected int age;          // protected：子类可直接访问
    String habitat;             // default：同包可访问
    public boolean isWild;      // public：任意访问（演示用，实际建议私有）

    // static 静态变量：属于类，所有实例共享
    static int totalAnimals = 0;

    // ---- 构造方法 ----
    public Animal(String name, int age) {
        this.name = name;   // this 消歧：区分字段与参数同名
        this.age = age;
        totalAnimals++;     // 每创建一个实例，计数+1
    }

    // ---- get/set 封装 ----
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    // static 静态方法：通过类名调用，不依赖实例
    public static int getTotalAnimals() {
        return totalAnimals;
    }

    // 普通方法（有默认实现）
    public void breathe() {
        System.out.println(name + " 在呼吸");
    }

    // 抽象方法：子类必须实现（多态的基础）
    public abstract void sound();

    // toString 方便打印
    @Override
    public String toString() {
        return getClass().getSimpleName() + "{name='" + name + "', age=" + age + "}";
    }
}
