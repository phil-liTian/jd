package com.jd.mallcoo.invitelease.host.task;

import com.jd.mallcoo.invitelease.task.core.job.DemoJob;
import com.jd.mallcoo.invitelease.task.core.service.QuartzService;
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

    public static final String GROUP_NAME = "DEMO_GROUP_NAME";

    @Autowired
    private QuartzService service;

    @Override
    public void onApplicationEvent(ContextRefreshedEvent contextRefreshedEvent) {
        //注册定时任务
        service.deleteJob("demoJobName", GROUP_NAME);
        service.addJob(DemoJob.class, "demoJobName", GROUP_NAME, "0/5 * * * * ?", null);
    }
}
