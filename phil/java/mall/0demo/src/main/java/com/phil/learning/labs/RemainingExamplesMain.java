package com.phil.learning.labs;

/** 一次运行 Day15–Day30 的有限本地实验，不连接外部中间件。 */
public class RemainingExamplesMain {
    public static void main(String[] args) throws Exception {
        for(int day=15;day<=30;day++) {
            String name="com.phil.learning.day"+day+".Day"+day+"Main";
            try{Class.forName(name).getMethod("main",String[].class).invoke(null,(Object)new String[0]);}
            catch(java.lang.reflect.InvocationTargetException e){throw new IllegalStateException("Day"+day+" 验证失败",e.getCause());}
        }
        System.out.println("\nDay15–Day30 本地示例全部验证通过。");
    }
}
