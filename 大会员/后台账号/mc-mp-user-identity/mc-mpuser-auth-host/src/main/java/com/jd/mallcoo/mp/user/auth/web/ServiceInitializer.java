package com.jd.mallcoo.mp.user.auth.web;

import com.alibaba.fastjson.parser.ParserConfig;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 10:39
 */
@EnableAspectJAutoProxy(proxyTargetClass = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.*"})
@RetrofitScan("com.jd.mallcoo.*")
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class})
@ServletComponentScan
public class ServiceInitializer {
    public static void main(String[] args) {
        //开启fastjson安全模式
        ParserConfig.getGlobalInstance().setSafeMode(true);
        SpringApplication.run(ServiceInitializer.class, args);
    }
}
