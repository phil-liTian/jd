package com.jd.mallcoo.custom.common.thread;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import javax.annotation.PreDestroy;
import java.util.concurrent.LinkedBlockingDeque;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

@Configuration
public class ThreadPoolConfig {

    @Bean(destroyMethod = "shutdown")
    public ThreadPoolExecutor threadPoolExecutor() {
        ThreadPoolExecutor executor = new ThreadPoolExecutor(5, 20, 60L, TimeUnit.SECONDS, new LinkedBlockingDeque<>());
        executor.prestartAllCoreThreads(); // 预启动所有核心线程
        return executor;
    }

//    @PreDestroy
//    public void shutdownThreadPoolExecutor() {
//        threadPoolExecutor.shutdown();
//    }
}