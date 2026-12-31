package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.service.MallCardUpService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;

import javax.annotation.Resource;

@DisallowConcurrentExecution
public class LadderMemberUpJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(LadderMemberDeRemindJob.class);
    @Resource
    private MallCardUpService mallCardUpService;

    /**
     * 升级job（每秒执行一次）
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            mallCardUpService.memberUpJob();
        } catch (Exception ex) {
            logger.error("upGradeJobError", ex);
        }
    }
}
