package oop;

/**
 * 矩形：与 Circle 同级，都继承 Shape
 *  - 体现【继承】的横向扩展：同一父类可以派生出多种子类
 *  - 同样重写 area()，为多态提供另一种实现
 */
public class Rectangle extends Shape {

    private double width;
    private double height;

    public Rectangle(String name, double width, double height) {
        super(name);
        this.width = width;
        this.height = height;
    }

    public double getWidth() { return width; }
    public double getHeight() { return height; }

    @Override
    public double area() {
        return width * height;
    }
}
