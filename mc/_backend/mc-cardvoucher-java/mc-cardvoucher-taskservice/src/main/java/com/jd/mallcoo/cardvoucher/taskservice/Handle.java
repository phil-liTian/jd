package com.jd.mallcoo.cardvoucher.taskservice;

import lombok.extern.slf4j.Slf4j;

import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;

/**
 * 任务处理抽象基类
 * 对应 C#: Mc.CardVoucher.TaskService.Handle
 */
@Slf4j
public abstract class Handle {

    /**
     * 同步线程通知事件 - 用于控制执行间隔
     */
    protected final CountDownLatch resetLatch;
    /**
     * 同步线程通知事件 - 用于等待线程结束
     */
    protected final CountDownLatch resetLatch2;

    /**
     * 工作线程
     */
    protected Thread thread = null;
    /**
     * 是否正在运行
     */
    protected volatile boolean isRun = false;
    /**
     * 服务名称
     */
    protected String serverName;
    /**
     * 间隔毫秒数
     */
    protected int intervalMilliseconds;

    /**
     * 是否首次执行
     */
    public boolean isFirst = true;

    /**
     * 处理工作的方法
     * @return 工作执行逻辑
     */
    protected abstract Runnable getProcessWorkAction();

    /**
     * 构造函数
     * @param serverName 服务名称
     * @param intervalMilliseconds 间隔毫秒数，默认1000ms
     */
    public Handle(String serverName, int intervalMilliseconds) {
        this.resetLatch = new CountDownLatch(1);
        this.resetLatch2 = new CountDownLatch(1);
        this.serverName = serverName;
        this.intervalMilliseconds = intervalMilliseconds;
    }

    /**
     * 构造函数（使用默认间隔1000ms）
     * @param serverName 服务名称
     */
    public Handle(String serverName) {
        this(serverName, 1000);
    }

    /**
     * 获取间隔时间
     * @return 间隔时间（毫秒）
     */
    protected long getIntervalMilliseconds() {
        return this.intervalMilliseconds;
    }

    /**
     * 运行服务
     */
    public void run() {
        if (!isRun) {
            isRun = true;

            thread = new Thread(() -> processWork());
            thread.setDaemon(true);
            thread.start();

            log.info("{}服务启动", serverName);
        }
    }

    /**
     * 停止服务
     */
    public void stop() {
        isRun = false;
        resetLatch.countDown();
        try {
            resetLatch2.await();
        } catch (InterruptedException e) {
            log.error("停止服务时被中断", e);
            Thread.currentThread().interrupt();
        }
    }

    /**
     * 处理工作
     */
    protected void processWork() {
        // 重置 latch2
        while (isRun) {
            try {
                if (!isFirst) {
                    Runnable action = getProcessWorkAction();
                    if (action != null) {
                        action.run();
                    }
                }

                if (isRun) {
                    // 等待指定时间或收到信号
                    try {
                        resetLatch.await(getIntervalMilliseconds(), TimeUnit.MILLISECONDS);
                    } catch (InterruptedException e) {
                        log.error("等待时被中断", e);
                        Thread.currentThread().interrupt();
                    }
                }
            } catch (Exception ex) {
                log.error("处理工作异常", ex);
            }

            isFirst = false;
        }

        log.info("{}服务停止", serverName);
        resetLatch2.countDown();
    }
}
