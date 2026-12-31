package com.jd.mallcoo.autoupdate;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * @author liangjuntang 
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.*"})
@EnableScheduling
public class ServiceInitializer {

    public static void main(String[] args) {
        SpringApplication.run(ServiceInitializer.class, args);
    }

}
