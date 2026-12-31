package oop;

/**
 * 继承 extends + 实现单接口
 * 多态：Dog 是 Animal，可赋值给 Animal 引用
 */
public class Dog extends Animal implements Swimmable {

    private String breed;   // 子类新增字段

    // 子类构造方法：super() 调用父类构造
    public Dog(String name, int age, String breed) {
        super(name, age);       // 必须首行
        this.breed = breed;
    }

    // 重写父类抽象方法（多态的体现）
    @Override
    public void sound() {
        System.out.println(getName() + " 汪汪叫");
    }

    // 实现接口方法
    @Override
    public void swim() {
        System.out.println(getName() + "(" + breed + ") 正在游泳，最大深度 " + MAX_DEPTH + "m");
    }

    public String getBreed() { return breed; }
}
