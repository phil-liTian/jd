package com.phil.learning.day04;

/** 观察默认值、字段初始化、构造方法；对象头等物理布局用笔记说明。 */
public class ObjectCreationDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day4 对象创建过程 ===");
        Order order = new Order("订单A"); // 断点：Step Into 构造链。
        Order alias = order; // 复制引用，不会创建第二个 Order。
        System.out.println("同一对象：" + (order == alias));
        System.out.println("字段：" + order.name + " / " + order.quantity);
        System.out.println("identityHashCode：" + System.identityHashCode(order) + "，它不是对象内存地址。");
        System.out.println("概念布局：对象头 + 实例字段 + 对齐填充；具体字节数依赖 JVM 配置。");
    }

    private static class BaseOrder {
        private BaseOrder() {
            // 子类字段初始化器尚未执行，但所有字段已经有默认值。
            Order child = (Order) this;
            System.out.println("父类构造中看到子类默认值：quantity=" + child.quantity + "，name=" + child.name);
            // 教学观察用；业务构造方法应避免调用可重写方法或暴露未完成构造的 this。
        }
    }

    private static class Order extends BaseOrder {
        private int quantity = 1;
        private String name;
        private Order(String name) {
            super();
            System.out.println("子类构造方法体开始：quantity=" + quantity + "，name=" + this.name);
            this.name = name;
        }
    }
}
