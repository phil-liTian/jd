package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.core.TSPConfig;
import com.jd.mallcoo.task.core.service.sendcouponline.SendCouponResultInformService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 异步发券结果通知Controller
 */
@Api(tags = "异步发券结果通知接口")
@RestController
@RequestMapping("Coupon/SendResultInform/v1")
public class SendCouponResultInformV1Controller {

    /**
     * 调度任务配置
     */
    @Autowired
    private TSPConfig tspConfig;

    /**
     * 异步发券结果通知任务Service
     */
    @Autowired
    private SendCouponResultInformService sendResultService;

    /**
     * 将需要执行的异步发券任务压入hangfire中
     *
     * @return 任务响应
     */
    @ApiOperation("将需要执行的异步发券任务压入hangfire中")
    @PostMapping("ToHangfire")
    public JobResponse<String> sendResultToHF() {
        return sendResultService.sendResultToHF();
    }

    /**
     * 通知对应业务
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @ApiOperation("通知对应业务")
    @PostMapping("Inform")
    public JobResponse<String> inform(@RequestBody JobRequestString request) {
        return sendResultService.inform(request);
    }
}