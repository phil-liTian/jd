package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.DonationService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 券转赠 Controller
 * 对应C#中的 DonationController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "券转赠")
@RequestMapping("Donation/v1/")
public class DonationController {

    @Autowired
    private DonationService donationService;

    /**
     * 领取转赠接口后续流程处理任务
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @PostMapping("ReceiveDonation/FollowUp")
    @Operation(summary = "领取转赠接口后续流程处理任务")
    public JobResponse<String> receiveDonationFollowUp(@RequestBody JobRequestString request) {
        return donationService.receiveDonationFollowUp(request);
    }
}
