package com.jd.mallcoo.crm.job.service.jobs;

import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.job.core.AsyncTaskBiz;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;


@DisallowConcurrentExecution
public class MemberUpgradeRemindJob extends QuartzJobBean {

    @Autowired
    private AsyncTaskBiz asyncTaskBiz;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        asyncTaskBiz.runTask(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG);
    }
}
