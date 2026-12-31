package oop;

/**
 * 主入口：演示所有 OOP 核心概念
 */
public class OopDemo {

    public static void main(String[] args) {

        // =================== 1. 类与对象、构造方法、this ===================
        System.out.println("===== 1. 类与对象 =====");
        Dog dog = new Dog("旺财", 3, "柴犬");
        Duck duck = new Duck("唐老鸭", 2);
        System.out.println(dog);    // toString
        System.out.println(duck);

        // =================== 2. static 静态变量 / 静态方法 ===================
        System.out.println("\n===== 2. static =====");
        // 通过类名访问静态成员，不依赖实例
        System.out.println("动物总数: " + Animal.getTotalAnimals());   // 2
        System.out.println("MAX_DEPTH (接口常量): " + Swimmable.MAX_DEPTH);

        // =================== 3. 封装 get/set ===================
        System.out.println("\n===== 3. 封装 =====");
        // dog.name = "xxx";   // 编译错误：private
        dog.setName("小黑");     // 只能通过 setter 修改
        System.out.println("改名后: " + dog.getName());

        // =================== 4. 继承 ===================
        System.out.println("\n===== 4. 继承 =====");
        dog.breathe();      // 继承自 Animal 的普通方法
        duck.breathe();

        // 子类访问 protected 字段
        dog.age = 4;
        System.out.println("Dog 直接访问 protected age: " + dog.age);

        // =================== 5. 多态 ===================
        System.out.println("\n===== 5. 多态 =====");
        // 父类引用指向子类对象：编译看左，运行看右
        Animal[] animals = { dog, duck };
        for (Animal a : animals) {
            a.sound();      // 运行时调用各自的 sound()，这就是多态
        }

        // 向下转型 + instanceof
        for (Animal a : animals) {
            if (a instanceof Swimmable s) {  // Java 16+ 模式匹配
                s.swim();
            }
            if (a instanceof Flyable f) {
                f.fly();
            }
        }

        // =================== 6. 接口与多实现 ===================
        System.out.println("\n===== 6. 接口与多实现 =====");
        // 接口引用
        Swimmable swimmer = duck;
        swimmer.swim();
        swimmer.floatOnWater();     // 接口 default 方法

        Flyable flyer = duck;
        flyer.fly();
        flyer.glide();              // 接口 default 方法

        // Duck 同时满足两个接口契约
        System.out.println("duck instanceof Swimmable: " + (duck instanceof Swimmable));
        System.out.println("duck instanceof Flyable:   " + (duck instanceof Flyable));

        // =================== 7. 访问修饰符总结 ===================
        System.out.println("\n===== 7. 访问修饰符 =====");
        System.out.println("private  → 仅 Animal 内部访问 name");
        System.out.println("protected→ Dog 可直接访问 age（继承）");
        System.out.println("default  → 同包可访问 habitat");
        System.out.println("public   → 任意访问 isWild");
        dog.isWild = false;
        duck.habitat = "湖泊";       // default：同包 OopDemo 可访问
        System.out.println("duck.habitat=" + duck.habitat);
    }
}
