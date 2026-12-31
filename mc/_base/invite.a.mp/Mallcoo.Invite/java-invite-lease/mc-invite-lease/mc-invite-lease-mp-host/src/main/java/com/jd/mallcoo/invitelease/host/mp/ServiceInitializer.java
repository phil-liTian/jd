package com.jd.mallcoo.invitelease.host.mp;

import com.alibaba.fastjson.parser.ParserConfig;
//import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.autoconfigure.mongo.MongoAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;

/**
 * mpapi启动类，swagger地址为 localhost:port/doc.html。
 *
 * @author mallcoo
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.invitelease.*", "com.jd.mallcoo.*","com.jdd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class, MongoAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.invitelease.*", "com.jd.mallcoo.*","com.jdd.mallcoo.*"})
public class ServiceInitializer {
    public static void main(String[] args) {
        //开启fastjson安全模式
//        ParserConfig.getGlobalInstance().setSafeMode(true);
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(ServiceInitializer.class);
    }
}
