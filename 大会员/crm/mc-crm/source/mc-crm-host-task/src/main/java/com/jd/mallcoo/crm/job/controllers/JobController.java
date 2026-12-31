package com.jd.mallcoo.crm.job.controllers;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.job.quartz.QuartzService;
import com.jd.mallcoo.crm.job.quartz.vo.JobAndTrigger;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.quartz.SchedulerException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("/job")
public class JobController {

    @Autowired
    private QuartzService service;

    /**
     * 查询任务列表
     *
     * @return
     */
    @GetMapping(value = "/queryjob")
    public BizResult<Page<JobAndTrigger>> queryjob(@RequestParam("pageNum") Integer pageIndex, @RequestParam("pageSize") Integer pageSize) {
        try {
            Page<JobAndTrigger> triggerList = service.getTriggerList(pageIndex, pageSize);
            return new BizResult(triggerList);
        } catch (Exception e) {
            return new BizResult<>(CodeEnum.Error.getCode(), e.toString());
        }
    }

    @RequestMapping("/startAllJobs")
    public BizResult<?> startAllJobs() {
        service.startAllJobs();
        return new BizResult<>();
    }


    @RequestMapping("/shutdownAllJobs")
    public BizResult<?> shutdownAllJobs() {
        service.shutdownAllJobs();
        return new BizResult<>();
    }


    @RequestMapping("/pausejob")
    public BizResult<?> pauseJob(@RequestParam String groupName, @RequestParam String jobName) {
        service.pauseJob(jobName, groupName);
        return new BizResult<>();
    }


    @RequestMapping("/resumejob")
    public BizResult<?> resumeJob(@RequestParam String groupName, @RequestParam String jobName) {
        service.resumeJob(jobName, groupName);
        return new BizResult<>();
    }

    @RequestMapping("/deljob")
    public Object delJob(@RequestParam String groupName, @RequestParam String jobName) {
        Map<String, Object> resultMap = new HashMap<>();
        service.deleteJob(jobName, groupName);
        resultMap.put("groupName", groupName);
        resultMap.put("jobName", jobName);
        return resultMap;
    }

    @RequestMapping("/triggerjob")
    public BizResult<?> triggerJob(@RequestParam String groupName, @RequestParam String jobName) throws SchedulerException {
        service.triggerJob(jobName, groupName);
        return new BizResult<>();
    }

    @RequestMapping("/updatejob")
    public BizResult<?> updateJob(@RequestParam String groupName, @RequestParam String jobName, @RequestParam String cronExp) {
        service.updateJob(jobName, groupName, cronExp, null);
        return new BizResult<>();
    }
}
