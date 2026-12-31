package com.jd.mallcoo.invitelease.host.task.controller;

import io.swagger.v3.oas.annotations.tags.Tag;
import com.jd.mallcoo.invitelease.task.core.service.QuartzService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;

/**
 * @author mallcoo
 */
@RestController
@RequestMapping("job")
@Tag(name = "任务")
public class JobController {

    @Autowired
    private QuartzService service;

    @RequestMapping("/startAllJobs")
    public String startAllJobs() {
        service.startAllJobs();
        return "true";
    }

    @RequestMapping("/shutdownAllJobs")
    public String shutdownAllJobs() {
        service.shutdownAllJobs();
        return "true";
    }

    @RequestMapping("/pauseJob")
    public String pauseJob(@RequestParam String groupName, @RequestParam String jobName) {
        service.pauseJob(jobName, groupName);
        return "true";
    }

    @RequestMapping("/resumeJob")
    public String resumeJob(@RequestParam String groupName, @RequestParam String jobName) {
        service.resumeJob(jobName, groupName);
        return "true";
    }

    @RequestMapping("/delJob")
    public Object delJob(@RequestParam String groupName, @RequestParam String jobName) {
        Map<String, Object> resultMap = new HashMap<>();
        service.deleteJob(jobName, groupName);
        resultMap.put("groupName", groupName);
        resultMap.put("jobName", jobName);
        return resultMap;
    }
}
