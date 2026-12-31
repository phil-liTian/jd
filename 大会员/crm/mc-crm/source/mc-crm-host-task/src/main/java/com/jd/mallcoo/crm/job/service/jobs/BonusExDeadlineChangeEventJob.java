package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.job.core.AsyncTaskBiz;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

/**
 * @author yuanchengman
 * @date 2022-12-12
 */
@DisallowConcurrentExecution
public class BonusExDeadlineChangeEventJob extends QuartzJobBean {
    @Autowired
    private AsyncTaskBiz asyncTaskBiz;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        asyncTaskBiz.runTask(MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT);
    }
}
