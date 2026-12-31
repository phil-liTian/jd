package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.rule.RuleChangeNotifyService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 渠道券模板变更发送通知事件任务controller
 */
@Api(tags = "渠道券模板变更发送通知事件任务接口")
@RestController
@RequestMapping("Rule/V1")
public class RuleV1Controller{

    /**
     * 渠道券模板变更发送通知事件任务service
     */
    @Autowired
    private RuleChangeNotifyService ruleChangeNotifyService;

    /**
     * 渠道券模板变更发送通知事件任务
     *
     * @return 任务响应
     */
    @ApiOperation("渠道券模板变更发送通知事件任务")
    @PostMapping("RuleChangeNotify")
    public JobResponse<String> ruleChangeNotify() {
        return ruleChangeNotifyService.sendNotify();
    }
}