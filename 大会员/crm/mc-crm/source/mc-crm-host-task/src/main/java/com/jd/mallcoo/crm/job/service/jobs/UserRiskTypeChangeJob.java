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
 * @date 2021-08-04
 */
@DisallowConcurrentExecution
public class UserRiskTypeChangeJob extends QuartzJobBean {

    @Autowired
    private AsyncTaskBiz asyncTaskBiz;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        asyncTaskBiz.runTask(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT);
    }
}
