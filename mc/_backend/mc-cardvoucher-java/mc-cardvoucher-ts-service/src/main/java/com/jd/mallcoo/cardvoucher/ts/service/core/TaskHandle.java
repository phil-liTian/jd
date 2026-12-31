package com.jd.mallcoo.cardvoucher.ts.service.core;

import lombok.extern.slf4j.Slf4j;

import java.time.Duration;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicBoolean;

/**
 * 任务处理基类
 * <p>
 * 对应 C#: Handle
 * </p>
 */
@Slf4j
public abstract class TaskHandle {

    protected final String serverName;
    protected final int intervalMilliseconds;
    protected final AtomicBoolean isRun = new AtomicBoolean(false);
    protected final AtomicBoolean isFirst = new AtomicBoolean(true);
    protected ScheduledExecutorService scheduler;

    /**
     * 获取执行间隔
     *
     * @return 间隔时间
     */
    protected abstract Duration getInterval();

    /**
     * 获取处理工作Runnable
     *
     * @return Runnable
     */
    protected abstract Runnable getProcessWorkRunnable();

    protected TaskHandle(String serverName) {
        this(serverName, 1000);
    }

    protected TaskHandle(String serverName, int intervalMilliseconds) {
        this.serverName = serverName;
        this.intervalMilliseconds = intervalMilliseconds;
    }

    /**
     * 运行
     */
    public void run() {
        if (isRun.compareAndSet(false, true)) {
            scheduler = Executors.newSingleThreadScheduledExecutor(r -> {
                Thread t = new Thread(r, serverName + "-Thread");
                t.setDaemon(true);
                return t;
            });

            Duration interval = getInterval();
            scheduler.scheduleWithFixedDelay(
                this::processWork,
                0,
                interval.toMillis(),
                TimeUnit.MILLISECONDS
            );

            log.info("{} 服务启动", serverName);
        }
    }

    /**
     * 停止
     */
    public void stop() {
        if (isRun.compareAndSet(true, false)) {
            if (scheduler != null && !scheduler.isShutdown()) {
                scheduler.shutdown();
                try {
                    if (!scheduler.awaitTermination(5, TimeUnit.SECONDS)) {
                        scheduler.shutdownNow();
                    }
                } catch (InterruptedException e) {
                    scheduler.shutdownNow();
                    Thread.currentThread().interrupt();
                }
            }
            log.info("{} 服务停止", serverName);
        }
    }

    /**
     * 处理工作
     */
    protected void processWork() {
        try {
            if (!isFirst.get()) {
                getProcessWorkRunnable().run();
            }
        } catch (Exception ex) {
            log.error("{} 处理异常", serverName, ex);
        } finally {
            isFirst.set(false);
        }
    }

    /**
     * 是否正在运行
     *
     * @return 是否运行中
     */
    public boolean isRunning() {
        return isRun.get();
    }
}
