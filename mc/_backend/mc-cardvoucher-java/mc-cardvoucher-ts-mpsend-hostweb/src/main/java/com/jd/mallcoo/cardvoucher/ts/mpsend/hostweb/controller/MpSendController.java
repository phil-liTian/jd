package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.controller;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.mpsend.MPSendRequestTaskRetryService;
import com.jd.mallcoo.cardvoucher.ts.service.mpsend.MpSendDisassembleService;
import com.jd.mallcoo.cardvoucher.ts.service.mpsend.MpSendImportBIUserService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 后台发券
 */
@RestController
@RequestMapping("MPSend/v1")
@Tag(name = "后台发券")
public class MpSendController extends BaseApiController {

    private final MpSendDisassembleService mpSendDisassembleService;
    private final MpSendImportBIUserService mpSendImportBIUserService;
    private final MPSendRequestTaskRetryService mpsendRequestTaskRetryService;

    @Autowired
    public MpSendController(MpSendDisassembleService mpSendDisassembleService,
                           MpSendImportBIUserService mpSendImportBIUserService,
                           MPSendRequestTaskRetryService mpsendRequestTaskRetryService) {
        this.mpSendDisassembleService = mpSendDisassembleService;
        this.mpSendImportBIUserService = mpSendImportBIUserService;
        this.mpsendRequestTaskRetryService = mpsendRequestTaskRetryService;
    }

    //region 后台发券任务执行分解并写入hangfire
    /**
     * 后台发券调用卡券接口进行发券
     * @return
     */
    @PostMapping("Disassemble/ToHangire")
    @Operation(summary = "后台发券任务执行分解并写入hangfire")
    public JobResponse<String> disassembleToHangire() {
        return mpSendDisassembleService.startDisassemble();
    }
    //endregion

    //region 后台发券任务从BI中拉取用户数据任务
    /**
     * 后台发券任务从BI中拉取用户数据任务
     * @return
     */
    @PostMapping("Import/ForBI")
    @Operation(summary = "后台发券任务从BI中拉取用户数据任务")
    public JobResponse<String> importForBI() {
        return mpSendImportBIUserService.importBIMPPutInCouponUserInfo();
    }
    //endregion

    //region 推送到hangfire中去的失败任务重试
    /**
     * 推送到hangfire中去的失败任务重试
     * @return
     */
    @PostMapping("Retry/FailTask")
    @Operation(summary = "推送到hangfire中去的失败任务重试")
    public JobResponse<String> retryFailTask() {
        return mpsendRequestTaskRetryService.retry();
    }
    //endregion
}
