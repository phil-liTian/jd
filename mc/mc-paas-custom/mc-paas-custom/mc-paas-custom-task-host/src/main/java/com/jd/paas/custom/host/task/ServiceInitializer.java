package com.jd.paas.custom.host.task;

import com.alibaba.fastjson.parser.ParserConfig;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.paas.custom.host.task.consumer.InviteCustomer;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.autoconfigure.mongo.MongoAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * 定时任务启动类
 *
 * @author mallcoo
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.paas.custom.*", "com.jd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class, MongoAutoConfiguration.class})
@ServletComponentScan
@EnableScheduling
@RetrofitScan({"com.jd.paas.custom.*", "com.jd.mallcoo.*"})
public class ServiceInitializer {

    private static final Logger logger = LoggerFactory.getLogger(ServiceInitializer.class);

    public static void main(String[] args) {
        try {
            //开启fastjson安全模式
            ParserConfig.getGlobalInstance().setSafeMode(true);
            SpringApplication.run(ServiceInitializer.class, args);
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
        }
    }

}
