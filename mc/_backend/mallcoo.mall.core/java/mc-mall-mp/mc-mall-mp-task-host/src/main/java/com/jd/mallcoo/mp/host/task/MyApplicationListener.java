package com.jd.mallcoo.mp.host.task;

import com.jd.mallcoo.mp.task.core.job.DayuechengShopJob;
import com.jd.mallcoo.mp.task.core.job.DemoJob;
import com.jd.mallcoo.mp.task.core.service.QuartzService;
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
    public static final String DAYUECHENG_GROUP_NAME = "DAYUECHENG_GROUP";

    @Autowired
    private QuartzService service;

    @Override
    public void onApplicationEvent(ContextRefreshedEvent contextRefreshedEvent) {
        //注册定时任务
        service.deleteJob("demoJobName", GROUP_NAME);
        service.addJob(DemoJob.class, "demoJobName", GROUP_NAME, "0/5 * * * * ?", null);

        // 注册大悦城商铺导入定时任务 - 每天执行一次
        // 对应 .NET: DayuechengShopJob.ShopService (await Task.Delay(TimeSpan.FromDays(1)))
        service.deleteJob("dayuechengShopJob", DAYUECHENG_GROUP_NAME);
        service.addJob(DayuechengShopJob.class, "dayuechengShopJob", DAYUECHENG_GROUP_NAME, "0 0 0 * * ?", null);
    }
}
