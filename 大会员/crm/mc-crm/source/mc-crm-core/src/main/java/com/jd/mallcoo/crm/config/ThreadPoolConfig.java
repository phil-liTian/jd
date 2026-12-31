package com.jd.mallcoo.crm.config;

import cn.hutool.core.thread.ThreadFactoryBuilder;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.GregorianCalendar;
import java.util.concurrent.*;
import java.util.concurrent.atomic.AtomicInteger;

/**
 * @author zzc
 */
@Configuration
public class ThreadPoolConfig {

    private static final Logger logger = LoggerFactory.getLogger(ThreadPoolConfig.class);

    @Bean
    public ExecutorService coreThreadPool() {
        ExecutorService executor = new ThreadPoolExecutor(5,
                20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<Runnable>(1000), new DefaultThreadFactory("coreThreadPool-"), new CoreThreadPolicy());
        return executor;
    }

    //region 升降级线程池
    /**
     * 升降级线程池
     *
     * @return
     */
    @Bean(name = "gradeThreadPool")
    public ExecutorService gradeThreadPool() {
        ExecutorService executor = new ThreadPoolExecutor(5,
                15, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<Runnable>(1000), new DefaultThreadFactory("gradeThreadPool-"), new CoreThreadPolicy());
        return executor;
    }

    @Bean(name = "gradeThreadPoolTwo")
    public ExecutorService gradeThreadPoolTwo() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("gradeThreadPoolTwo-").build());
        return executor;
    }

    @Bean(name = "gradeUpThreadPoolTwo")
    public ExecutorService gradeUpThreadPoolTwo() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("gradeThreadPoolTwo-").build());
        return executor;
    }
    //endregion

    //region 积分订单化
    /**
     * 积分订单化
     *
     * @return
     */
//    @Bean(name = "bonusOrderThreadPool")
//    public ExecutorService bonusOrderThreadPool() {
//        ExecutorService executor = new ThreadPoolExecutor(5,
//                15, 60, TimeUnit.SECONDS,
//                new LinkedBlockingQueue<Runnable>(1000), new DefaultThreadFactory("bonusOrderThreadPool-"), new CoreThreadPolicy());
//        return executor;
//    }

    @Bean(name = "bonusOrderThreadPoolTwo")
    public ExecutorService bonusOrderThreadPoolTwo() {
        ExecutorService executor = new ThreadPoolExecutor(10, 60, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("bonusOrderThreadPoolTwo-").build());
        return executor;
    }
    @Bean(name = "bonusOrderThreadPoolTwo2")
    public ExecutorService bonusOrderThreadPoolTwo2() {
        ExecutorService executor = new ThreadPoolExecutor(10, 60, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("bonusOrderThreadPoolTwo2-").build());
        return executor;
    }

    //endregion

    //region 积分订单化重算
    /**
     * 积分订单化重算
     *
     * @return
     */
//    @Bean(name = "bonusOrderUserBackrollThreadPool")
//    public ExecutorService bonusOrderUserBackrollThreadPool() {
//        ExecutorService executor = new ThreadPoolExecutor(5,
//                15, 60, TimeUnit.SECONDS,
//                new LinkedBlockingQueue<Runnable>(1000), new DefaultThreadFactory("bonusOrderUserBackrollThreadPool-"), new CoreThreadPolicy());
//        return executor;
//    }

    @Bean(name = "bonusOrderUserBackrollThreadPoolTwo")
    public ExecutorService bonusOrderUserBackrollThreadPoolTwo() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("bonusOrderUserBackrollThreadPoolTwo-").build());
        return executor;
    }
    @Bean(name = "consumerProductBonusTaskTwo")
    public ExecutorService consumerProductBonusTask() {
        ExecutorService executor = new ThreadPoolExecutor(10, 10, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("consumerProductBonusTaskTwo-").build());
        return executor;
    }

    //endregion

    //region 积分订单化清零多线程
    /**
     * 积分订单化清零多线程
     *
     * @return
     */
//    @Bean(name = "bonusOrderClearRun")
//    public ExecutorService bonusOrderClearRun() {
//        ExecutorService executor = new ThreadPoolExecutor(5,
//                10, 60, TimeUnit.SECONDS,
//                new LinkedBlockingQueue<Runnable>(1000), new DefaultThreadFactory("bonusOrderClearRun-"), new CoreThreadPolicy());
//        return executor;
//    }

    @Bean("bonusOrderClearRunTwo")
    public ExecutorService bonusOrderClearRunTwo() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("bonusOrderClearRunTwo-").build());
        return executor;
    }

    @Bean("bonusOrderBasicBonusClearTaskThread")
    public ExecutorService bonusOrderBasicBonusClearTaskThread() {
        ExecutorService executor = new ThreadPoolExecutor(10, 20, 60, TimeUnit.SECONDS,
                new LinkedBlockingQueue<>(2000),
                ThreadFactoryBuilder.create().setNamePrefix("bonusOrderBasicBonusClearTaskThread-").build());
        return executor;
    }

    //endregion


    /**
     * 核心线程池拒绝策略,线程池满转到主线程运行
     */
    public class CoreThreadPolicy implements RejectedExecutionHandler {


        private ThreadPoolExecutor.CallerRunsPolicy callerRunsPolicy = new ThreadPoolExecutor.CallerRunsPolicy();

        public CoreThreadPolicy() {
        }

        /**
         * Executes task r in the caller's thread, unless the executor has been shut down, in which case the task is discarded.
         *
         * @param r the runnable task requested to be executed
         * @param e the executor attempting to execute this task
         */
        @Override
        public void rejectedExecution(Runnable r, ThreadPoolExecutor e) {
            logger.warn(String.format("线程池已满:%s,%s", r.toString(), e.toString()));
            callerRunsPolicy.rejectedExecution(r, e);
        }
    }

    static class DefaultThreadFactory implements ThreadFactory {
        private final ThreadGroup group;
        private final AtomicInteger threadNumber = new AtomicInteger(1);
        private final String namePrefix;

        DefaultThreadFactory(String namePrefix) {
            SecurityManager s = System.getSecurityManager();
            group = (s != null) ? s.getThreadGroup() : Thread.currentThread().getThreadGroup();
            this.namePrefix = namePrefix;
        }

        @Override
        public Thread newThread(Runnable r) {
            Thread t = new Thread(group, r, namePrefix + threadNumber.getAndIncrement(), 0);
            if (t.isDaemon()) {
                t.setDaemon(false);
            }
            if (t.getPriority() != Thread.NORM_PRIORITY) {
                t.setPriority(Thread.NORM_PRIORITY);
            }
            return t;
        }
    }
}
