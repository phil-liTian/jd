package com.jd.mallcoo.crm.mp.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.concurrent.ExecutorService;
import java.util.concurrent.ForkJoinPool;

/**
 * @author Administrator
 */
@Configuration
public class ThreadPoolConfig {

    @Bean
    public ExecutorService coreThreadPool() {
        ForkJoinPool pool = new ForkJoinPool();
        return pool;
    }
}
