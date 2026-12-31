package com.jd.mallcoo.custom.host.service.web;

import com.ccb.sdk.CCBSDK;
import com.ccb.sdk.Config;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.mallcoo.bizlock.aop.annotation.EnableBizLock;
import com.jd.mallcoo.ccb.util.ConfigUtil;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetShopPayAmountModel;
import org.apache.commons.logging.Log;
import org.apache.commons.logging.LogFactory;
import org.springframework.beans.factory.InitializingBean;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.autoconfigure.mongo.MongoAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.EnableAspectJAutoProxy;
import org.springframework.core.io.ClassPathResource;
import org.springframework.scheduling.annotation.EnableAsync;
import com.alibaba.fastjson.parser.ParserConfig;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.*;
import java.util.stream.Collectors;

/**
 * mpapi启动类
 *
 * @author mallcoo
 */
@EnableAspectJAutoProxy(proxyTargetClass = true, exposeProxy = true)
@ComponentScan(basePackages = {"com.jd.mallcoo.custom.*", "com.jd.mallcoo.*", "com.jdd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class, MongoAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.custom.*", "com.jd.mallcoo.*", "com.jdd.mallcoo.*"})
@EnableAsync
@EnableBizLock(group = "mc-custom-host-service")
public class ServiceInitializer implements InitializingBean {
    private static Log log = LogFactory.getLog(ServiceInitializer.class);

    public static void main(String[] args) {
        //开启fastjson安全模式
//        ParserConfig.getGlobalInstance().setSafeMode(true);
        System.setProperty("fastjson.parser.safeMode", "true");
        SpringApplication.run(ServiceInitializer.class);
    }

    @Override
    public void afterPropertiesSet() throws Exception {
        try {
            ConfigUtil.loadCert("ccbconf/config.properties");
            CCBSDK.init(new Config());
        } catch (Exception ex) {
            log.warn("加载证书异常:" + ex.getMessage());
        }
    }
}

