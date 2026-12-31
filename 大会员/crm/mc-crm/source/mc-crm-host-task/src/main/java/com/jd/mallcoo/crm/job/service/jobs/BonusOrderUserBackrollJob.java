package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.service.BonusOrderService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;

@DisallowConcurrentExecution
public class BonusOrderUserBackrollJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(BonusOrderBasicBonusClearUpdateJob.class);
    @Resource
    private BonusOrderService bonusOrderService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    /**
     * 用户积分重算（每分钟执行一次）
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                bonusOrderService.userBackrollAsync();
            }
        } catch (Exception ex) {
            logger.error("userBackrollAsync", ex);
        }
    }
}