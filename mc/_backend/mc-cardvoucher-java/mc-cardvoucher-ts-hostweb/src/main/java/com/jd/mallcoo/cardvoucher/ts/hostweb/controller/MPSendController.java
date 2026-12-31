package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.mpsend.MPSendCouponService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 后台发券 Controller
 * 对应C#中的 MPSendController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "后台发券")
@RequestMapping("MPSend/v1/")
public class MPSendController {

    @Autowired
    private MPSendCouponService mpSendCouponService;

    /**
     * 后台发券调用卡券接口进行发券
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @PostMapping("SendCoupon")
    @Operation(summary = "后台发券调用卡券接口进行发券")
    public JobResponse<String> sendCoupon(@RequestBody JobRequestString request) {
        return mpSendCouponService.sendCoupon(request);
    }
}
