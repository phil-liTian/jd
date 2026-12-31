package com.jd.mallcoo.crm.job;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import net.javacrumbs.shedlock.spring.annotation.EnableSchedulerLock;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * 入口
 *
 * @author zzc
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class})
@ServletComponentScan
@EnableScheduling
@EnableSchedulerLock(defaultLockAtMostFor = "5s")
@RetrofitScan({"com.jd.mallcoo.*"})
public class ServiceInitializer {

    public static void main(String[] args) {
        SpringApplication.run(ServiceInitializer.class, args);
    }

}
