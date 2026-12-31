package com.jd.paas.custom.task.core.job;

import com.jd.paas.custom.task.core.repository.mongo.ExperienceRepository;
import lombok.extern.slf4j.Slf4j;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

/**
 * 活动到期停用定时任务
 *
 * @author penghaiqing3
 */
@DisallowConcurrentExecution
@Slf4j
public class ActivityExperienceJob extends QuartzJobBean {

    @Autowired
    private ExperienceRepository experienceRepository;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        // log.info("定时任务开始执行");
        try {
            // 执行具体的任务
            long modifiedCount = experienceRepository.disableExpiredActivities();
            log.info("成功停用 {} 个到期活动", modifiedCount);
        } catch (Exception e) {
            log.error("活动到期停用处理异常: {}", e.getMessage(), e);
            throw new RuntimeException("活动到期停用处理失败", e);
        }
    }

}
