package com.jd.mallcoo.track.rest;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

/**
 * Web 服务启动类，配置 Spring Boot 应用的基础设置。
 * <p>包括组件扫描、Servlet 组件扫描、AOP 代理等配置。</p>
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.*", "com.jdd.mallcoo.*"})
@SpringBootApplication()
@ServletComponentScan
public class ServiceInitializer {

    /**
     * 应用程序入口
     *
     * @param args 命令行参数
     */
    public static void main(String[] args) {
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(ServiceInitializer.class, args);
    }
}
