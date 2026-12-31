package com.jd.mallcoo.custom.host.open.web;

import com.alibaba.fastjson.parser.ParserConfig;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.mallcoo.bizlock.aop.annotation.EnableBizLock;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.autoconfigure.mongo.MongoAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.scheduling.annotation.EnableAsync;

/**
 * openapi启动类
 *
 * @author mallcoo
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.custom.*", "com.jd.mallcoo.*","com.jdd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class, MongoAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.custom.*", "com.jd.mallcoo.*","com.jdd.mallcoo.*"})
@EnableAsync
@EnableBizLock(group = "mc-custom-host-api")
public class ServiceInitializer {
    public static void main(String[] args) {
        //开启fastjson安全模式
//        ParserConfig.getGlobalInstance().setSafeMode(true);
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(ServiceInitializer.class);
    }
}
