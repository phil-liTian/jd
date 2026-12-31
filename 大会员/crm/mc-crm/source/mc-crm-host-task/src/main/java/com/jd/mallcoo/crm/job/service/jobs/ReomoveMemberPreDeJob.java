package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.service.BonusClearService;
import com.jd.mallcoo.crm.service.MallCardDeService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;

@DisallowConcurrentExecution
public class ReomoveMemberPreDeJob extends QuartzJobBean {
    private static final Logger logger = LoggerFactory.getLogger(ReomoveMemberPreDeJob.class);

    @Resource
    private MallCardDeService mallCardDeService;

    /**
     * 积分清零（每天凌晨执行）
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            mallCardDeService.reomoveMemberPreDe();
        } catch (Exception ex) {
            logger.error("ReomoveMemberPreDeJob", ex);
        }
    }
}
