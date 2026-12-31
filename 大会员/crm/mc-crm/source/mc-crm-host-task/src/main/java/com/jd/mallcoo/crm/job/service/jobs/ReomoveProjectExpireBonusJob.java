package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.service.BonusClearService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;

@DisallowConcurrentExecution
public class ReomoveProjectExpireBonusJob extends QuartzJobBean {
    private static final Logger logger = LoggerFactory.getLogger(BonusClearRemindJob.class);
    @Resource
    private BonusClearService bonusClearService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    /**
     * 积分清零（每天凌晨执行）
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                bonusClearService.reomoveProjectExpireBonus();
                bonusClearService.reomoveActiveProduceBonus();
            }
        } catch (Exception ex) {
            logger.error("ReomoveProjectExpireBonusJob", ex);
        }
    }
}
