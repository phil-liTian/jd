package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.sendcouponline.SendCouponLineService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 异步发券Controller
 */
@Api(tags = "异步发券接口")
@RestController
@RequestMapping("Coupon/SendLine/v1")
public class SendCouponLineV1Controller {

    /**
     * 异步发券任务Service
     */
    @Autowired
    private SendCouponLineService sendCouponLineService;

    /**
     * 将需要执行的异步发券任务压入hangfire中
     *
     * @return 任务响应
     */
    @ApiOperation("将需要执行的异步发券任务压入hangfire中")
    @PostMapping("ToHangfire")
    public JobResponse<String> sendCouponLineToHF() {
        return sendCouponLineService.sendCouponLineToHF();
    }

    /**
     * 执行异步发券
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @ApiOperation("执行异步发券")
    @PostMapping("Send")
    public JobResponse<String> sendLine(@RequestBody JobRequestString request) {
        return sendCouponLineService.sendLine(request);
    }

    /**
     * 历史异步发券任务清理
     *
     * @return 任务响应
     */
    @ApiOperation("历史异步发券任务清理")
    @PostMapping("TimingClean")
    public JobResponse<String> timingClean() {
        return sendCouponLineService.timingClean();
    }
}