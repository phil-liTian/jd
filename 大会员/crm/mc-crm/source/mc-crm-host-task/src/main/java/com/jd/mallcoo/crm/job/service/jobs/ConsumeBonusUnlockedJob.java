package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.service.ConsumeService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

/**
 * 释放处理中的退货退积分
 *
 * @author yuanchengman
 * @date 2021-03-24
 */
@DisallowConcurrentExecution
public class ConsumeBonusUnlockedJob extends QuartzJobBean {

    private static final Logger LOGGER = LoggerFactory.getLogger(ConsumeBonusUnlockedJob.class);

    @Autowired
    private ConsumeService consumeService;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            consumeService.unlockReturnBonus();
        } catch (Exception ex) {
            LOGGER.error("ConsumeBonusUnlockedJob.Error", ex);
        }
    }
}
