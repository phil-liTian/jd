package com.jd.mallcoo.crm.mp.web.controllers;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.mp.client.TaskServiceApi;
import com.jd.mallcoo.crm.mp.client.model.task.JobAndTrigger;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/job")
public class JobController {

    @Autowired
    private TaskServiceApi service;

    /**
     * 查询任务列表
     *
     * @return
     */
    @GetMapping(value = "/queryjob")
    public BizResult<Page<JobAndTrigger>> queryjob(@RequestParam("pageNum") Integer pageIndex, @RequestParam("pageSize") Integer pageSize) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType() != 1) {
            //内部用户
            return new BizResult<>(-1, "非内部用户无法访问");
        }
        return service.queryJob(pageIndex, pageSize);
    }

    @RequestMapping("/pausejob")
    public BizResult<String> pauseJob(@RequestParam String groupName, @RequestParam String jobName) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType() != 1) {
            //内部用户
            return new BizResult<>(-1, "非内部用户无法访问");
        }

        service.pauseJob(groupName, jobName);
        return new BizResult<>();
    }


    @RequestMapping("/resumejob")
    public BizResult<String> resumeJob(@RequestParam String groupName, @RequestParam String jobName) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType() != 1) {
            //内部用户
            return new BizResult<>(-1, "非内部用户无法访问");
        }
        service.resumeJob(groupName, jobName);
        return new BizResult<>();
    }

    @RequestMapping("/triggerjob")
    public BizResult<String> triggerJob(@RequestParam String groupName, @RequestParam String jobName) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType() != 1) {
            //内部用户
            return new BizResult<>(-1, "非内部用户无法访问");
        }
        service.triggerJob(groupName, jobName);
        return new BizResult<>();
    }

    @RequestMapping("/updatejob")
    public BizResult<?> updateJob(@RequestParam String groupName, @RequestParam String jobName, @RequestParam String cronExp) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType() != 1) {
            //内部用户
            return new BizResult<>(-1, "非内部用户无法访问");
        }
        service.updateJob(groupName, jobName, cronExp);
        return new BizResult<>();
    }
}