package com.phil.learning.day04;

import java.io.IOException;
import java.io.InputStream;

/** 正常委派与针对一个类的子加载器优先策略；不改变 JDK 类加载规则。 */
public class ClassLoadingDemo {
    private static final String TARGET = "com.phil.learning.day04.LoadedType";

    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day4 类加载与初始化 ===");
        ClassLoader application = ClassLoadingDemo.class.getClassLoader();
        for (ClassLoader loader = application; loader != null; loader = loader.getParent()) {
            System.out.println("加载器：" + loader);
        }
        System.out.println("String 的加载器：" + String.class.getClassLoader() + "（null 表示启动加载器）");
        Class<?> loaded = Class.forName(TARGET, false, application); // 加载但不主动初始化。
        System.out.println("取得 Class，不要求执行静态初始化：" + loaded.getName());
        Class.forName(TARGET, true, application); // 断点：首次运行进入 LoadedType 的 static 块。
        Class<?> childType = new TargetFirstLoader(application).loadClass(TARGET);
        Object childObject = childType.getDeclaredConstructor().newInstance();
        System.out.println("类名相同：" + loaded.getName().equals(childType.getName()));
        System.out.println("Class 相同：" + (loaded == childType));
        System.out.println("父加载器类型可接收子加载器对象：" + loaded.isInstance(childObject));
        System.out.println(childType.getMethod("describe").invoke(childObject));
        System.out.println("类型身份由二进制类名和定义它的类加载器共同决定。");
    }

    private static class TargetFirstLoader extends ClassLoader {
        private TargetFirstLoader(ClassLoader parent) { super(parent); }

        @Override
        protected Class<?> loadClass(String name, boolean resolve) throws ClassNotFoundException {
            synchronized (getClassLoadingLock(name)) {
                Class<?> type = findLoadedClass(name);
                if (type == null) {
                    // 只让目标类优先由本加载器定义；其余类遵循父类的正常委派路径。
                    type = name.equals(TARGET) ? findClass(name) : super.loadClass(name, false);
                }
                if (resolve) resolveClass(type);
                return type;
            }
        }

        @Override
        protected Class<?> findClass(String name) throws ClassNotFoundException {
            String resource = name.replace('.', '/') + ".class";
            try (InputStream input = getParent().getResourceAsStream(resource)) {
                if (input == null) throw new ClassNotFoundException(name);
                byte[] bytes = input.readAllBytes();
                return defineClass(name, bytes, 0, bytes.length); // 断点：相同字节由不同加载器定义。
            } catch (IOException e) {
                throw new ClassNotFoundException(name, e);
            }
        }
    }
}
