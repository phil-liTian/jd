package com.phil.learning.day03;

import java.lang.reflect.Constructor;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/** 反射获取构造方法、字段和方法；示例只访问本工程的类。 */
public class ReflectionDemo {
    public static Object invokePrivate(Object target, String name, Class<?>[] types, Object... args)
            throws ReflectiveOperationException {
        // getDeclaredMethod 获取当前类声明的方法，含 private；不自动查找父类声明。
        Method method = target.getClass().getDeclaredMethod(name, types);
        if (!method.trySetAccessible()) throw new IllegalAccessException("方法不允许反射访问");
        return method.invoke(target, args); // 断点：进入被调用方法，观察 target 和 args。
    }

    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day3 反射 ===");
        Class<?> type = Class.forName("com.phil.learning.day03.ReflectionDemo$Profile");
        Constructor<?> constructor = type.getDeclaredConstructor(String.class);
        if (!constructor.trySetAccessible()) throw new IllegalAccessException("构造方法不可访问");
        Object profile = constructor.newInstance("张三");
        Field name = type.getDeclaredField("name");
        if (!name.trySetAccessible()) throw new IllegalAccessException("字段不可访问");
        System.out.println("读取 private 字段：" + name.get(profile));
        name.set(profile, "李四");
        System.out.println("调用 private 方法：" + invokePrivate(profile, "greet", new Class<?>[]{String.class}, "你好"));
        try {
            invokePrivate(profile, "greet", new Class<?>[]{String.class}, "");
        } catch (InvocationTargetException e) {
            // 被调用方法的异常会被包装，根因位于 getCause()。
            System.out.println("反射调用异常的 cause：" + e.getCause());
        }
    }

    private static class Profile {
        private String name;
        private Profile(String name) { this.name = name; }
        private String greet(String prefix) {
            if (prefix.isBlank()) throw new IllegalArgumentException("问候语不能为空");
            return prefix + "，" + name;
        }
    }
}
