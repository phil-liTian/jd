package com.phil.learning.day08;

import org.springframework.aop.framework.ProxyFactory;
import org.springframework.aop.support.AopUtils;
import org.springframework.boot.WebApplicationType;
import org.springframework.boot.builder.SpringApplicationBuilder;
import com.phil.learning.Week02Application;

/** 自动关闭上下文，观察初始化/销毁、作用域和两种代理，不启动 HTTP 服务。 */
public class Day08Main {
    public static void main(String[] args) {
        try (var context = new SpringApplicationBuilder(Week02Application.class)
                .web(WebApplicationType.NONE).run(args)) {
            System.out.println("singleton 同一实例：" + (context.getBean("singletonSample") == context.getBean("singletonSample")));
            System.out.println("prototype 同一实例：" + (context.getBean("prototypeSample") == context.getBean("prototypeSample")));
            System.out.println(context.getBean(LifecycleBean.class).touch());
            demonstrateProxy(false);
            demonstrateProxy(true);
        }
        CircularDependencyDemo.run();
    }
    private static void demonstrateProxy(boolean classProxy) {
        ProxyFactory factory = new ProxyFactory(new HelloServiceImpl());
        factory.setInterfaces(HelloService.class);
        factory.setProxyTargetClass(classProxy);
        factory.addAdvice((org.aopalliance.intercept.MethodInterceptor) invocation -> {
            System.out.println("代理：调用前");
            Object result = invocation.proceed();
            System.out.println("代理：调用后");
            return result;
        });
        HelloService proxy = (HelloService) factory.getProxy();
        System.out.println("JDK=" + AopUtils.isJdkDynamicProxy(proxy) + ", CGLIB=" + AopUtils.isCglibProxy(proxy));
        System.out.println(proxy.hello());
    }
    public interface HelloService { String hello(); }
    public static class HelloServiceImpl implements HelloService {
        public String hello() { return "真实方法执行"; }
    }
}
