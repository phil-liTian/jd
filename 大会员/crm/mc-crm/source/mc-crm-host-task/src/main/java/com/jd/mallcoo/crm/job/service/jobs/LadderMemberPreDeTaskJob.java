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
public class LadderMemberPreDeTaskJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(LadderMemberDeRemindJob.class);

    @Resource
    private MallCardDeService mallCardDeService;

    /**
     * 根据Task表生产降级预计算（每秒执行一次）
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            mallCardDeService.mallCardPreDeTaskJob();
        } catch (Exception ex) {
            logger.error("mallCardPreDeTaskJob", ex);
        }
    }
}
