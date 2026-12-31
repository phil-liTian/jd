package com.jd.paas.custom.task.core.job;

import com.jd.paas.custom.task.core.client.cydyc.CYDYCClient;
import lombok.extern.slf4j.Slf4j;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

/**
 * pos券核销规则自动上下架
 *
 * @author penghaiqing3
 */
@DisallowConcurrentExecution
@Slf4j
public class CouponVerifyRuleStatusChangeJob extends QuartzJobBean {

    @Autowired
    private CYDYCClient cydycClient;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        // log.info("定时任务开始执行");
        // 执行具体的任务
        try {
            cydycClient.refreshCouponVerifyRule();
        }
        catch (Exception e) {
            log.error("定时任务执行失败", e);
        }
    }
}
