package com.phil.learning.day04;

/** 用于观察类初始化和不同类加载器定义的类型身份。 */
public class LoadedType {
    static { System.out.println("LoadedType 执行类初始化，加载器=" + LoadedType.class.getClassLoader()); }
    public String describe() { return "来自 " + getClass().getClassLoader(); }
}
