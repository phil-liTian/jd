package com.jd.mallcoo.custom.mpcore.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.scheduling.concurrent.ThreadPoolTaskExecutor;
import org.springframework.beans.factory.annotation.Value;

import java.util.concurrent.Executor;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.ThreadPoolExecutor;

/**
 * 绿能预清零任务线程池配置
 * 
 * @author JoyCode
 * @date 2024-11-28
 */
@Configuration
public class PreClearEnergyThreadPoolConfig {

    /**
     * 绿能预清零任务专用线程池
     * 针对IO密集型任务进行优化配置
     */
    @Bean("preClearEnergyExecutor")
    public Executor preClearEnergyExecutor(
        @Value("${thread.pool.pre-clear.core-size:4}") int corePoolSize,
        @Value("${thread.pool.pre-clear.max-size:8}") int maxPoolSize,
        @Value("${thread.pool.pre-clear.queue-capacity:200}") int queueCapacity) {

        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        
        // // 获取CPU核心数
        // int corePoolSize = Runtime.getRuntime().availableProcessors();
        
        // 核心线程数：CPU核心数
        executor.setCorePoolSize(corePoolSize);
        
        // 最大线程数：CPU核心数 * 2 (IO密集型任务)
        executor.setMaxPoolSize(maxPoolSize);
        
        // 队列容量：避免内存溢出的同时保证足够的缓冲
        executor.setQueueCapacity(queueCapacity);
        
        // 线程空闲时间：60秒
        executor.setKeepAliveSeconds(60);
        
        // 线程名称前缀
        executor.setThreadNamePrefix("PreClearEnergy-");
        
        // 拒绝策略：调用者运行策略，避免任务丢失
        // executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        // 使用AbortPolicy并记录日志
        // 风险：当线程池满载时，任务会在调用线程中执行
        // 后果：可能阻塞主业务线程，影响系统响应性能
        // 建议：考虑使用 AbortPolicy 并配合熔断机制
        executor.setRejectedExecutionHandler((r, executor1) -> {
            // log.warn("PreClearEnergy thread pool is full, rejecting task: {}", r);
            throw new RejectedExecutionException("Task rejected");
        });
        
        // 等待所有任务结束后再关闭线程池
        executor.setWaitForTasksToCompleteOnShutdown(true);
        
        // 等待时间：30秒
        executor.setAwaitTerminationSeconds(30);
        
        executor.initialize();
        return executor;
    }
}