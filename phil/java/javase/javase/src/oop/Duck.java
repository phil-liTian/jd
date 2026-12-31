package oop;

/**
 * 多实现示例：一个类同时实现多个接口
 * Java 不支持多继承（类），但支持实现多个接口
 */
public class Duck extends Animal implements Swimmable, Flyable {

    public Duck(String name, int age) {
        super(name, age);
    }

    @Override
    public void sound() {
        System.out.println(getName() + " 嘎嘎叫");
    }

    // 实现 Swimmable
    @Override
    public void swim() {
        System.out.println(getName() + " 鸭子在游泳");
    }

    // 实现 Flyable
    @Override
    public void fly() {
        System.out.println(getName() + " 鸭子在飞翔");
    }

    // 若两个接口有同名 default 方法，必须在此显式覆盖，否则编译报错
    // 本例两接口无冲突，无需处理
}
