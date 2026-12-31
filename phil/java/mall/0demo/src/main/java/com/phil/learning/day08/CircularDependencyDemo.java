package com.phil.learning.day08;

import org.springframework.beans.BeansException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.*;

/** 只在独立容器中演示循环依赖，综合应用保持默认禁止循环依赖。 */
public class CircularDependencyDemo {
    public static void main(String[] args) { run(); }
    public static void run() {
        demonstrate(false, SetterConfiguration.class);
        demonstrate(true, SetterConfiguration.class);
        demonstrate(true, ConstructorConfiguration.class);
    }
    private static void demonstrate(boolean allow, Class<?> configuration) {
        try (var context = new AnnotationConfigApplicationContext()) {
            context.getDefaultListableBeanFactory().setAllowCircularReferences(allow);
            context.register(configuration);
            try {
                context.refresh();
                System.out.println(configuration.getSimpleName() + " allowCircular=" + allow + "：创建成功");
            } catch (BeansException e) {
                System.out.println(configuration.getSimpleName() + " allowCircular=" + allow + "：创建失败（预期）");
            }
        }
    }
    public static class SetterConfiguration {
        @Bean public SetterA setterA() { return new SetterA(); }
        @Bean public SetterB setterB() { return new SetterB(); }
    }
    public static class SetterA {
        private SetterB b;
        @Autowired public void setB(SetterB b) { this.b = b; }
        public SetterB getB() { return b; }
    }
    public static class SetterB {
        private SetterA a;
        @Autowired public void setA(SetterA a) { this.a = a; }
        public SetterA getA() { return a; }
    }
    public static class ConstructorConfiguration {
        @Bean public ConstructorA constructorA(ConstructorB b) { return new ConstructorA(b); }
        @Bean public ConstructorB constructorB(ConstructorA a) { return new ConstructorB(a); }
    }
    public record ConstructorA(ConstructorB b) {}
    public record ConstructorB(ConstructorA a) {}
}
