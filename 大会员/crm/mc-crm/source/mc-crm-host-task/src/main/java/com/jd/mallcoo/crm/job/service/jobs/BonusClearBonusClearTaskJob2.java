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
public class BonusClearBonusClearTaskJob2 extends QuartzJobBean {
    private static final Logger logger = LoggerFactory.getLogger(BonusClearRemindJob.class);
    @Resource
    private BonusClearService bonusClearService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    /**
     * 积分清零任务表清零(每10秒钟执行)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
//        try {
//            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
//            if (!isStop) {
//                bonusClearService.bonusOrderBasicBonusClearTaskAsync2();
//            }
//        } catch (Exception ex) {
//            logger.error("bonusOrderBasicBonusClearTaskAsync", ex);
//        }
    }
}
