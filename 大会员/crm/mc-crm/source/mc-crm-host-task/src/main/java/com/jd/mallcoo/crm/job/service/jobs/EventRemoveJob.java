package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.job.core.AsyncTaskBiz;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;
import org.springframework.stereotype.Component;

/**
 * 删除旧的事件记录定时任务
 *
 * @author yuanchengman
 * @date 2021-11-04
 */
@Component
@DisallowConcurrentExecution
public class EventRemoveJob extends QuartzJobBean {
    @Autowired
    private AsyncTaskBiz asyncTaskBiz;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        asyncTaskBiz.removeOldLogs();
    }
}
