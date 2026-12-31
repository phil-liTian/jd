package oop;

/**
 * 形状示例主入口：集中演示【封装】、【继承】、【多态】三大特性
 *
 * 三大特性对照：
 *   封装 → Shape 的 name 私有 + get/set；Circle / Rectangle 的字段也都私有
 *   继承 → Circle、Rectangle 都 extends Shape，复用父类的 getName / toString
 *   多态 → Shape[] 装着不同子类对象，循环调用 area() 时各自走自己的实现
 */
public class ShapeDemo {

    public static void main(String[] args) {

        // =================== 1. 封装 ===================
        System.out.println("===== 1. 封装：字段私有，通过 get/set 访问 =====");
        Circle circle = new Circle("小圆", 2.0);
        Rectangle rect = new Rectangle("长方形", 3.0, 4.0);

        // circle.name = "xxx";   // 编译错误：name 是 private，外部不能直接访问
        circle.setName("大圆");    // 只能通过 setter 修改
        System.out.println("circle.name = " + circle.getName());
        System.out.println("rect.name  = " + rect.getName());

        // =================== 2. 继承 ===================
        System.out.println("\n===== 2. 继承：子类复用父类成员 =====");
        // circle / rect 直接调用父类继承来的 getName() 和 toString()
        // 自己无需再写一遍，这就是继承的核心价值：代码复用
        System.out.println(circle);   // 父类 toString() 内又调用 area()，会回到子类实现
        System.out.println(rect);

        // =================== 3. 多态 ===================
        System.out.println("\n===== 3. 多态：父类引用，子类实现 =====");
        // 父类引用数组，装着不同子类对象
        Shape[] shapes = {
            circle,
            rect,
            new Circle("微型圆", 1.0)
        };

        // 同一条调用语句 s.area()，运行时根据实际对象类型分派
        //   - 编译期：看左边的 Shape，知道有 area() 这个方法可调
        //   - 运行期：看右边的实际对象，调用各自重写后的 area()
        // 这就是"同一个调用，多种行为"——多态
        for (Shape s : shapes) {
            System.out.printf("%-6s 面积 = %.2f%n", s.getName(), s.area());
        }

        // =================== 总结 ===================
        System.out.println("\n===== 总结 =====");
        System.out.println("封装：隐藏内部状态（private 字段 + get/set），外部只能通过受控接口访问");
        System.out.println("继承：子类 extends 父类，复用父类的字段和方法，并可以扩展自己的");
        System.out.println("多态：父类引用指向子类对象，调用同名方法时执行子类的实现");
    }
}
