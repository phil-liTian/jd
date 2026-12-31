package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.job.core.AsyncTaskBiz;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

/**
 * 积分清零后通知
 *
 * @author yuanchengman
 * @date 2021-11-12
 */
@DisallowConcurrentExecution
public class BonusChangeBizJob extends QuartzJobBean {
    @Autowired
    private AsyncTaskBiz asyncTaskBiz;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        asyncTaskBiz.runTask(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG);
    }
}
