package com.jd.mallcoo.crm.job.config;

import cn.hutool.core.thread.ThreadFactoryBuilder;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.concurrent.ExecutorService;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/**
 * @author yuanchengman
 * @date 2022-12-14
 */
@Configuration("TaskThreadPoolConfig")
public class ThreadPoolConfig {

    @Bean("taskExecutor")
    public ExecutorService executor() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("AsyncTaskBiz-").build());
        return executor;
    }
}
