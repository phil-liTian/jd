package com.jd.mallcoo.custom.host.service.web.config;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.task.TaskRejectedException;
import org.springframework.scheduling.concurrent.ThreadPoolTaskExecutor;

/**
 * 绿能清零定时任务专用线程池
 *
 * 背景：清零任务(Calc 全表遍历、批量推送)为分钟~小时级长任务，此前复用共享的
 * {@code threadPoolExecutor}(ThreadPoolConfig：core=5 + 无界队列，实际固定 5 线程)，
 * 会与在线业务(社区内容审核、储值卡支付确认等在请求线程上 get() 同步等待的子任务)
 * 互相争抢线程，长任务占满核心线程后在线接口会被整体拖慢甚至超时。
 * 故为清零任务单独建池，与在线业务彻底隔离。
 *
 * 配置说明：
 * - core=max=4：覆盖清零日 00:00 最坏并发——RemindCalc + ExecuteCalc 两个小时级长任务
 *   同时在跑(各占 1 线程)，仍为两个每秒调度的 Push 任务留出线程，避免 Push 被 Calc
 *   挤到排队甚至拒绝，导致该时段推送延迟、调度端连续收到失败；
 * - 有界队列(10)：Push 任务绝大多数是毫秒级 quick-fail(Redis 锁未抢到即返回)，几秒
 *   的缓冲已足够；深队列无意义——重复的 Push 互相被锁挡住，只会推迟暴露堆积；
 * - 拒绝策略：抛出异常由 Controller 捕获并返回失败，让调度端感知并重试
 *   (任务均幂等：Calc 有 CLEAR 明细唯一索引、Push 有 Redis 锁 + DB 原子占位)，
 *   严禁 Discard/CallerRuns——丢弃会让 Calc 当日缺失且无人知晓，
 *   调用者运行会把长任务拉回 HTTP 线程，重新引发调度端超时重试问题。
 */
@Configuration
public class HJEnergyClearThreadPoolConfig {

    private static final Logger logger = LoggerFactory.getLogger(HJEnergyClearThreadPoolConfig.class);

    /**
     * 绿能清零任务专用线程池
     * 参数可通过配置中心覆盖：thread.pool.hj-energy-clear.*
     */
    @Bean("hjEnergyClearExecutor")
    public ThreadPoolTaskExecutor hjEnergyClearExecutor(
            @Value("${thread.pool.hj-energy-clear.core-size:4}") int corePoolSize,
            @Value("${thread.pool.hj-energy-clear.max-size:4}") int maxPoolSize,
            @Value("${thread.pool.hj-energy-clear.queue-capacity:10}") int queueCapacity) {

        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        executor.setCorePoolSize(corePoolSize);
        executor.setMaxPoolSize(maxPoolSize);
        executor.setQueueCapacity(queueCapacity);
        executor.setKeepAliveSeconds(60);
        executor.setThreadNamePrefix("HJEnergyClear-");
        // 有界队列满时抛 TaskRejectedException，由提交方(Controller)捕获后返回失败，交调度端重试
        executor.setRejectedExecutionHandler((r, ex) -> {
            logger.error("绿能清零专用线程池已满(队列容量耗尽)，拒绝新任务，等待调度端重试");
            throw new TaskRejectedException("HJEnergyClear thread pool is full, task rejected");
        });
        // 优雅停机：停机时等待最多 60 秒让在跑任务收尾，超时强制中断；
        // Calc 半成品由既有的「已有CLEAR明细→置3+error」口径兜底，不会重复扣减
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        executor.initialize();
        return executor;
    }
}
