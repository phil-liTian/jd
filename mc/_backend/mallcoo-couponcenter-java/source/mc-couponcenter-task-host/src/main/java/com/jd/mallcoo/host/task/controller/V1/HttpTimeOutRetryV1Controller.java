package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.TimeOutRetryService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * http请求超时重试
 */
@Api(tags = "http请求超时重试接口")
@RestController
@RequestMapping("HttpTimeOut/v1")
public class HttpTimeOutRetryV1Controller {

    /**
     * 超时重试service
     */
    @Autowired
    private TimeOutRetryService timeOutRetryService;

    /**
     * 超时重试任务
     *
     * @return 任务响应
     */
    @ApiOperation("超时重试任务")
    @PostMapping("Retry")
    public JobResponse<String> timeOutRetry() {
        timeOutRetryService.start();
        return new JobResponse<>().ok("触发完成");
    }
}