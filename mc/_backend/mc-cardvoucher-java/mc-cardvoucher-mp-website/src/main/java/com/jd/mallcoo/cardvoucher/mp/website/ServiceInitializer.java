package com.jd.mallcoo.cardvoucher.mp.website;

import com.alibaba.fastjson.parser.ParserConfig;
//import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitScan;
import org.mybatis.spring.annotation.MapperScan;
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
@MapperScan("com.jd.mallcoo.cardvoucher.mp.repository.mapper")
@ComponentScan(basePackages = {"com.jd.mallcoo.cardvoucher.mp.*", "com.jd.mallcoo.*", "com.jdd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class, MongoAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.cardvoucher.mp.*", "com.jd.mallcoo.*", "com.jdd.mallcoo.*"})
public class ServiceInitializer {
    public static void main(String[] args) {
        //开启fastjson安全模式
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(ServiceInitializer.class);
    }
}
