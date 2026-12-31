package com.jd.mallcoo.cardvoucher.export.hostweb.controller;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.taskservice.export.ExportUnificationService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.concurrent.CompletableFuture;

/**
 * 导出Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Export/")
@Tag(name = "数据导出")
public class ExportController extends BaseApiController {

    @Autowired
    private ExportUnificationService exportUnificationService;

    /**
     * 数据导出 - 券明细列表
     *
     * @return 任务响应
     */
    @Operation(summary = "数据导出 - 券明细列表")
    @RequestMapping(value = "CardVoucherInfoListServiceTask",method = {RequestMethod.GET, RequestMethod.POST})
    public JobResponse<String> cardVoucherInfoListServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.cardVoucherInfoListServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 猫管家券明细列表
     *
     * @return 任务响应
     */
    @PostMapping("McCardVoucherInfoListServiceTask")
    @GetMapping("McCardVoucherInfoListServiceTask")
    @Operation(summary = "数据导出 - 猫管家券明细列表")
    public JobResponse<String> mcCardVoucherInfoListServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.mcCardVoucherInfoListServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 券库存投放记录列表
     *
     * @return 任务响应
     */
    @PostMapping("CardVoucherPutInChannelServiceTask")
    @GetMapping("CardVoucherPutInChannelServiceTask")
    @Operation(summary = "数据导出 - 券库存投放记录列表")
    public JobResponse<String> cardVoucherPutInChannelServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.cardVoucherPutInChannelServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 主动发券
     *
     * @return 任务响应
     */
    @PostMapping("DeliveryPointListServiceTask")
    @GetMapping("DeliveryPointListServiceTask")
    @Operation(summary = "数据导出 - 主动发券")
    public JobResponse<String> deliveryPointListServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.deliveryPointListServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 后台发券详情
     *
     * @return 任务响应
     */
    @PostMapping("MPPutInCouponListServiceTask")
    @GetMapping("MPPutInCouponListServiceTask")
    @Operation(summary = "数据导出 - 后台发券详情")
    public JobResponse<String> mpPutInCouponListServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.mpPutInCouponListServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 第三方券记录
     *
     * @return 任务响应
     */
    @PostMapping("ThirdPartyVCodeServiceTask")
    @GetMapping("ThirdPartyVCodeServiceTask")
    @Operation(summary = "数据导出 - 第三方券记录")
    public JobResponse<String> thirdPartyVCodeServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.thirdPartyVCodeServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 券转赠记录
     *
     * @return 任务响应
     */
    @PostMapping("CouponDonationExportTask")
    @GetMapping("CouponDonationExportTask")
    @Operation(summary = "数据导出 - 券转赠记录")
    public JobResponse<String> couponDonationExportTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.couponDonationExportServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }

    /**
     * 数据导出 - 券码
     *
     * @return 任务响应
     */
    @PostMapping("CouponCodeExportServiceTask")
    @GetMapping("CouponCodeExportServiceTask")
    @Operation(summary = "数据导出 - 券码")
    public JobResponse<String> couponCodeExportServiceTask() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            exportUnificationService.couponCodeExportServiceTaskLock();
        });

        return JobResponse.ok(null, "触发完成");
    }
}
