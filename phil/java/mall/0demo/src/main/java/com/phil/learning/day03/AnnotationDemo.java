package com.phil.learning.day03;

import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Before;
import org.springframework.context.annotation.AnnotationConfigApplicationContext;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

/** Spring AOP：方法上添加 @PrintOnCall，通过 Spring Bean 调用时自动打印。 */
public class AnnotationDemo {
    public static void main(String[] args) {
        System.out.println("\n=== Day3 自定义注解与 Spring AOP ===");
        // 只启动这个例子的 Spring 容器，不启动 Web 服务或数据库。
        try (var context = new AnnotationConfigApplicationContext(DemoConfiguration.class)) {
            // Spring 已经自动创建代理，调用者直接使用业务类即可。
            OrderService service = context.getBean(OrderService.class);
            System.out.println(service.payOrder("订单001"));
            System.out.println(service.payOrder("订单002"));
            // 没有 @PrintOnCall 的方法不会触发打印。
            System.out.println(service.queryOrder("订单001"));
        }
    }

    @Configuration
    @EnableAspectJAutoProxy(proxyTargetClass = true) // 开启 AOP，使用类代理，无需定义接口。
    public static class DemoConfiguration {
        @Bean
        public OrderService orderService() {
            return new OrderService();
        }

        @Bean
        public PrintOnCallAspect printOnCallAspect() {
            return new PrintOnCallAspect();
        }
    }

    /** 切面负责执行注解对应的动作。 */
    @Aspect
    public static class PrintOnCallAspect {
        // @annotation 匹配带有这个注解的方法；@Before 表示在业务方法执行前处理。
        @Before("@annotation(com.phil.learning.day03.PrintOnCall)")
        public void printBeforeCall() {
            System.out.println("我被调用了");
        }
    }

    public static class OrderService {
        @PrintOnCall
        public String payOrder(String orderId) {
            return "已支付订单：" + orderId;
        }

//        @PrintOnCall
        public String queryOrder(String orderId) {
            return "查询订单：" + orderId;
        }
    }
}
