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
public class BonusOrderConsumerProductBonusJob2 extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(BonusOrderConsumerProductBonusJob2.class);
    @Resource
    private BonusOrderService bonusOrderService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    /**
     * 基础积分生产，积分使用，活动积分生产(每秒执行一次)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                bonusOrderService.consumerProductBonusTask2();
            }
        } catch (Exception ex) {
            logger.error("consumerProductBonusTask2", ex);
        }
    }
}