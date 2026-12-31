package com.jd.paas.custom.host.task;

import com.jd.paas.custom.task.core.job.ActivityExperienceJob;
import com.jd.paas.custom.task.core.job.CouponVerifyRuleStatusChangeJob;
import com.jd.paas.custom.task.core.job.RefundCompensateOrderJob;
import com.jd.paas.custom.task.core.service.QuartzService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.ApplicationListener;
import org.springframework.context.event.ContextRefreshedEvent;
import org.springframework.stereotype.Component;

/**
 * 定时任务注册入口
 *
 * @author mallcoo
 */
@Component
public class MyApplicationListener implements ApplicationListener<ContextRefreshedEvent> {

    public static final String GROUP_NAME = "PASS_CUSTOM_GROUP_NAME";

    @Autowired
    private QuartzService service;

    @Override
    public void onApplicationEvent(ContextRefreshedEvent contextRefreshedEvent) {
        //注册定时任务
        service.deleteJob("RefundCompensateOrderJob", GROUP_NAME);
        service.addJob(RefundCompensateOrderJob.class, "RefundCompensateOrderJob", GROUP_NAME, "0/3 * * * * ?", null);

        service.deleteJob("CouponVerifyRuleStatusChangeJob", GROUP_NAME);
        service.addJob(CouponVerifyRuleStatusChangeJob.class, "CouponVerifyRuleStatusChangeJob", GROUP_NAME, "0/2 * * * * ?", null);
        service.addJob(ActivityExperienceJob.class, "ActivityExperienceJob", GROUP_NAME, "0/2 * * * * ?", null);
    }
}
