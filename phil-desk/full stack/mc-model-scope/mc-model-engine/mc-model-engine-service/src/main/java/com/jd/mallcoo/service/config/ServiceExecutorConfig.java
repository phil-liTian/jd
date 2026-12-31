package com.jd.mallcoo.service.config;

import com.alibaba.ttl.threadpool.TtlExecutors;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.scheduling.concurrent.ThreadPoolTaskExecutor;

import java.util.concurrent.Executor;
import java.util.concurrent.ThreadPoolExecutor;

/**
 * service 模块专用异步线程池配置。
 *
 * <p>将 common 的 asyncExecutor（混跑模型调用 / 落库 / 幂等回填）按负载特征拆分：
 * <ul>
 *   <li>modelInvokeExecutor：模型并发调用（重 IO），core 较大、queue 较小快速失败</li>
 *   <li>lightweightExecutor：元数据落库 / 幂等回填（轻量），queue 较大允许排队</li>
 * </ul>
 * 两者均用 TtlExecutors 包装以传递 traceId 等上下文。</p>
 *
 * @author mallcoo
 */
@Configuration
public class ServiceExecutorConfig {

    private static final Logger logger = LoggerFactory.getLogger(ServiceExecutorConfig.class);

    @Bean("modelInvokeExecutor")
    public Executor modelInvokeExecutor(
            @Value("${service.executor.model-invoke.core:64}") int core,
            @Value("${service.executor.model-invoke.max:128}") int max,
            @Value("${service.executor.model-invoke.queue:50}") int queue,
            @Value("${service.executor.model-invoke.keep-alive:60}") int keepAlive) {
        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        executor.setCorePoolSize(core);
        executor.setMaxPoolSize(max);
        executor.setQueueCapacity(queue);
        executor.setKeepAliveSeconds(keepAlive);
        executor.setThreadNamePrefix("model-invoke-");
        // 重 IO 池满时由调用线程直接执行，避免任务丢失
        executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        executor.initialize();
        executor.setPrestartAllCoreThreads(true);
        return TtlExecutors.getTtlExecutor(executor);
    }

    @Bean("lightweightExecutor")
    public Executor lightweightExecutor(
            @Value("${service.executor.lightweight.core:8}") int core,
            @Value("${service.executor.lightweight.max:32}") int max,
            @Value("${service.executor.lightweight.queue:500}") int queue,
            @Value("${service.executor.lightweight.keep-alive:60}") int keepAlive) {
        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        executor.setCorePoolSize(core);
        executor.setMaxPoolSize(max);
        executor.setQueueCapacity(queue);
        executor.setKeepAliveSeconds(keepAlive);
        executor.setThreadNamePrefix("lightweight-");
        // 元数据落库为审计用途（非关键路径）：池+队列打满时丢弃新任务并告警，绝不回退到
        // 调用线程（CallerRunsPolicy）执行——否则会在响应已计算完后把 Tomcat 请求线程拖住
        // 数百毫秒（落库含多次 Mongo RTT），反噬整体吞吐与 P99。丢弃需配合告警观察溢出频率。
        executor.setRejectedExecutionHandler((r, exec) ->
                logger.error("lightweightExecutor 队列已满，丢弃元数据落库任务 active={} queue={}",
                        exec.getActiveCount(),
                        exec.getQueue().size()));
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        executor.initialize();
        executor.setPrestartAllCoreThreads(true);
        return TtlExecutors.getTtlExecutor(executor);
    }
}
