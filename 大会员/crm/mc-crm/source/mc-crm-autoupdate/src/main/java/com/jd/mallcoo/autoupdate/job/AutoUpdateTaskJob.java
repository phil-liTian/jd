package com.jd.mallcoo.autoupdate.job;

import com.jd.mallcoo.autoupdate.service.AutoUpdateTaskService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

/**
 * @author liangjuntang
 */
@Component
public class AutoUpdateTaskJob {
    private static final Logger logger = LoggerFactory.getLogger(AutoUpdateTaskJob.class);
    @Resource
    private AutoUpdateTaskService autoUpdateTaskService;

    /**
     * 是否有任务在运行
     */
    private Boolean running = false;

    /**
     * 循环次数
     */
    private long round = 0L;
    private final long MAX_ROUND = 1000000L;

    @Scheduled(initialDelay = (1000 * 3), fixedDelay = (1000 * 30))
    private void execAutoUpdate() {
        try {
            // 有任务在运行时，则忽略
            if (running) {
                return;
            }

            // 设置任务在运行中
            running = true;
            logger.info(String.format("==========循环 Round %,d ==========", ++round));
            if (round > MAX_ROUND) {
                round = 0L;
                logger.info("重置循环Round计数");
            }

            // 执行任务
            autoUpdateTaskService.executeAutoUpdateTask();

        } catch (Exception ex) {
            logger.error("ExecAutoUpdate", ex);
        } finally {
            running = false;
        }
    }
}
