package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.service.MallCardDeService;
import com.jd.mallcoo.crm.service.MallCardUpService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;


@DisallowConcurrentExecution
public class LadderMemberDeRemindJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(LadderMemberDeRemindJob.class);
    @Resource
    private MallCardUpService mallCardUpService;
    @Resource
    private MallCardDeService mallCardDeService;

    /**
     * 预降级提醒服务(每天凌晨0点执行)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            logger.info("LadderMemberDeRemindJob fired");
            mallCardDeService.mallCardDeRemindJob();
        } catch (Exception ex) {
            logger.error("mallCardDeRemindJob", ex);
        }
    }
}
