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
public class BonusClearAddTaskBonusOrderClearRemindJob extends QuartzJobBean {
    private static final Logger logger = LoggerFactory.getLogger(BonusClearRemindJob.class);
    @Resource
    private BonusClearService bonusClearService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    /**
     * 发送消息提醒任务(每天0点执行)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                logger.info("BonusClearAddTaskBonusOrderClearRemindJob fired");
                bonusClearService.addTaskBonusOrderClearRemindAsync();
            }
        } catch (Exception ex) {
            logger.error("addTaskBonusOrderClearRemindAsync", ex);
        }
    }
}
