package com.jd.mallcoo.data.exportservice;

import com.jd.mallcoo.data.exportservice.job.ExportTaskJob;
import com.jd.mallcoo.data.exportservice.service.QuartzService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.ApplicationListener;
import org.springframework.context.event.ContextRefreshedEvent;
import org.springframework.stereotype.Component;

/**
 * @author yuanchengman
 * @date 2022-08-08
 */
@Component
public class MyApplicationListener implements ApplicationListener<ContextRefreshedEvent> {
    @Autowired
    private QuartzService service;

    @Override
    public void onApplicationEvent(ContextRefreshedEvent event) {
        service.deleteJob("ExportTaskJob", "DefaultGroup");
        service.addJob(ExportTaskJob.class, "ExportTaskJob", "DefaultGroup", "0/3 * * * * ?", null);
    }

}
