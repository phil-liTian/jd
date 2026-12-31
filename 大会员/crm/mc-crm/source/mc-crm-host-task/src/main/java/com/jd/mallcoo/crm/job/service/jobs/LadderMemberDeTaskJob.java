package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.service.MallCardDeService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;

@DisallowConcurrentExecution
public class LadderMemberDeTaskJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(LadderMemberDeRemindJob.class);
    @Resource
    private MallCardDeService mallCardDeService;

    /**
     * 根据预降级表进行降级服务(每天凌晨0点执行)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            logger.info("LadderMemberDeTaskJob fired");
            mallCardDeService.mallCardDeTaskJobs();
        } catch (Exception ex) {
            logger.error("mallCardDeTaskJob", ex);
        }
    }
}
