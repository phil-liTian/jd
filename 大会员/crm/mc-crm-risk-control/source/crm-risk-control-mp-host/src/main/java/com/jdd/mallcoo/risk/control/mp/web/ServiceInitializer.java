package com.jdd.mallcoo.risk.control.mp.web;

import com.alibaba.fastjson.parser.ParserConfig;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class})
@ServletComponentScan
@ComponentScan(basePackages = {"com.jdd.mallcoo.*", "com.jd.mallcoo.*"})
@RetrofitScan({"com.jdd.mallcoo.*", "com.jd.mallcoo.*"})
public class ServiceInitializer {

    public static void main(String[] args) {
        //开启fastjson安全模式
        ParserConfig.getGlobalInstance().setSafeMode(true);
        SpringApplication.run(ServiceInitializer.class, args);
    }
}