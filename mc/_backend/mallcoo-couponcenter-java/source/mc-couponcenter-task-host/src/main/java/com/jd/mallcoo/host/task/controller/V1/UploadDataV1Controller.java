package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.UploadUseState.UploadCouponUseStateService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 上传数据controller
 */
@Api(tags = "上传数据接口")
@RestController
@RequestMapping("UploadData/V1")
public class UploadDataV1Controller {

    /**
     * 券状态变更service
     */
    @Autowired
    private UploadCouponUseStateService couponUseStateService;

    /**
     * 券状态变更上传订阅任务
     *
     * @return 任务响应
     */
    @ApiOperation("券状态变更上传订阅任务")
    @PostMapping("CouponUseState")
    public JobResponse<String> couponUseState() {
        couponUseStateService.subscribe_UploadCardVoucherUseState();
        return new JobResponse<>().ok("触发完成");
    }
}