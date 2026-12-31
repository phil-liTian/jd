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
public class LadderMemberPreDeBackrollJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(LadderMemberDeRemindJob.class);
    @Resource
    private MallCardDeService mallCardDeService;

    /**
     * 根据重算表重算预降级服务(每分钟执行一次)
     */
    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            mallCardDeService.mallCardPreDeBackrollAsync();
        } catch (Exception ex) {
            logger.error("mallCardPreDeBackrollJob", ex);
        }
    }
}
