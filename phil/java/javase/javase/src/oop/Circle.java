package oop;

/**
 * 圆形：演示【继承】
 *  - extends Shape，复用父类的 name 字段与 getName/setName/toString 方法
 *  - 子类新增自己的字段 radius（同样私有，保持封装）
 *  - 实现父类的抽象方法 area()，为多态提供自己的实现
 */
public class Circle extends Shape {

    private double radius;     // 子类新增字段

    public Circle(String name, double radius) {
        super(name);           // 调用父类构造方法，必须放在首行
        this.radius = radius;
    }

    public double getRadius() { return radius; }
    public void setRadius(double radius) { this.radius = radius; }

    // 重写父类抽象方法 → 多态的体现之一
    @Override
    public double area() {
        return Math.PI * radius * radius;
    }
}
