package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.SendCouponSyncTaskService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券信息同步controller
 */
@Api(tags = "券信息同步接口")
@RestController
@RequestMapping("Coupon/Sync/v1")
public class CouponSyncV1Controller {

    /**
     * 生命周期service
     */
    @Autowired
    private SendCouponSyncTaskService sendCouponSyncService;

    /**
     * 将需要执行的发券同步任务压入hangfire中
     *
     * @return 任务响应
     */
    @ApiOperation("将需要执行的发券同步任务压入hangfire中")
    @PostMapping("SendCoupon/ToHangfire")
    public JobResponse<String> sendCouponSyncToHangfire() {
        return sendCouponSyncService.sendCouponSyncToHangfire();
    }

    /**
     * 发券同步任务处理
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @ApiOperation("发券同步任务处理")
    @PostMapping("SendCoupon/DataSync")
    public JobResponse<String> couponSync(@RequestBody JobRequestString request) {
        return sendCouponSyncService.couponSync(request);
    }
}