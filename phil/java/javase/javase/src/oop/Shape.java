package oop;

/**
 * 形状基类：演示【封装】
 *  - 字段私有（private），通过 getter/setter 对外暴露
 *  - 抽象方法 area() 由子类实现，是多态的基础
 */
public abstract class Shape {

    private String name;        // 封装：私有字段，外部无法直接访问

    public Shape(String name) {
        this.name = name;       // this 消歧：区分字段与同名参数
    }

    // 封装：对外提供受控的读/写访问
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    // 抽象方法：子类必须实现
    public abstract double area();

    @Override
    public String toString() {
        return name + " [面积=" + area() + "]";
    }
}
