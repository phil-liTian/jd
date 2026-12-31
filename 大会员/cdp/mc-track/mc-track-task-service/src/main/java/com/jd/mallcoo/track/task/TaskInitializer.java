package com.jd.mallcoo.track.task;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * 任务服务启动类，配置 Spring Boot 应用的基础设置。
 * <p>包括组件扫描、Retrofit 扫描、定时任务启用等配置。</p>
 */
@RetrofitScan({"com.jd.mallcoo.*"})
@ComponentScan(basePackages = {"com.jd.mallcoo.*"})
@EnableScheduling
@SpringBootApplication()
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
public class TaskInitializer {

    /**
     * 应用程序入口
     *
     * @param args 命令行参数
     */
    public static void main(String[] args) {
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(TaskInitializer.class, args);
    }
}
