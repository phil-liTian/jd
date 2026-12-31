package com.jd.mallcoo.common.config;

import com.alibaba.ttl.threadpool.TtlExecutors;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.scheduling.annotation.AsyncConfigurer;
import org.springframework.scheduling.annotation.EnableAsync;
import org.springframework.scheduling.concurrent.ThreadPoolTaskExecutor;

import java.util.concurrent.Executor;
import java.util.concurrent.ThreadPoolExecutor;

@Configuration
@EnableAsync
public class AsyncThreadPoolConfig implements AsyncConfigurer {

    private final AsyncExecutorProperties properties;
    private ThreadPoolTaskExecutor executor;

    public AsyncThreadPoolConfig(AsyncExecutorProperties properties) {
        this.properties = properties;
    }

    @Bean("asyncExecutor")
    @Override
    public Executor getAsyncExecutor() {
        executor = new ThreadPoolTaskExecutor();
        // Apollo 优先，yml 默认值兜底；queueCapacity 仅初始化时有效，无法热更新
        executor.setCorePoolSize(properties.getCorePoolSize());
        executor.setMaxPoolSize(properties.getMaxPoolSize());
        executor.setQueueCapacity(properties.getQueueCapacity());
        executor.setKeepAliveSeconds(properties.getKeepAliveSeconds());
        executor.setThreadNamePrefix(properties.getThreadNamePrefix());
        executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        executor.initialize();
        executor.setPrestartAllCoreThreads(true);
        return TtlExecutors.getTtlExecutor(executor);
    }
}