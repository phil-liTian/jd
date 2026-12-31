package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.controller;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.mpsend.MpSendMsgService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 后台发券推送消息Controller
 */
@RestController
@RequestMapping("MpSendMsg/v1/")
@Tag(name = "后台发券推送消息")
public class MpSendMsgController extends BaseApiController {

    private final MpSendMsgService mpSendMsgService;

    @Autowired
    public MpSendMsgController(MpSendMsgService mpSendMsgService) {
        this.mpSendMsgService = mpSendMsgService;
    }

    //region 后台发券 - 用户发消息解禁任务
    /**
     * 后台发券 - 用户发消息解禁任务
     * @return
     */
    @PostMapping("LiftBanUserTask")
    @Operation(summary = "后台发券 - 用户发消息解禁任务")
    public JobResponse<String> liftBanUserTask() {
        return  mpSendMsgService.liftBanUserTask();
    }
    //endregion


    //region 后台发券 - 用户发券成功后发消息任务
    /**
     * 后台发券 - 用户发券成功后发消息任务
     * @return
     */
    @PostMapping("SendUserMsgTask")
    @Operation(summary = "后台发券 - 用户发券成功后发消息任务")
    public JobResponse<String> sendUserMsgTask() {
        return mpSendMsgService.sendUserMsgTask();
    }
    //endregion
}
