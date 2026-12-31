package com.jd.mallcoo.mp.host.mp.task;

import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.service.GeneratePDFInfoService;
import com.jd.mallcoo.mp.mp.core.service.GenerateQRCodeService;
import com.jd.mallcoo.mp.mp.core.service.PqrCodeExportService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 任务调度控制器
 * 将原来的定时任务转为可手动触发的接口
 */
@RestController
@RequestMapping("/task")
@Tag(name = "任务调度接口", description = "任务调度相关接口")
@Slf4j
public class TaskController extends BaseController {

    @Autowired
    private PqrCodeExportService pqrCodeExportService;

    @Autowired
    private GeneratePDFInfoService generatePDFInfoService;

    @Autowired
    private GenerateQRCodeService generateQRCodeService;

    /**
     * 执行带参二维码导出任务
     */
    @PostMapping("/execExport")
    @Operation(summary = "执行带参二维码导出任务")
    public ApiResponse<String> execExport() {
        try {
            pqrCodeExportService.executeExportTask();
            return success("success");
        } catch (Exception e) {
            log.error("execExport error", e);
            return fail(e.getMessage());
        }
    }

    /**
     * 生成PDF文件
     */
    @PostMapping("/exportPdf")
    @Operation(summary = "生成PDF文件")
    public ApiResponse<String> exportPdf() {
        try {
            generatePDFInfoService.generatePdf();
            return success("success");
        } catch (Exception e) {
            log.error("exportPdf error", e);
            return fail(e.getMessage());
        }
    }

    /**
     * 生成二维码
     */
    @PostMapping("/generateCode")
    @Operation(summary = "生成二维码")
    public ApiResponse<String> generateCode() {
        try {
            generateQRCodeService.generateQRCode();
            return success("success");
        } catch (Exception e) {
            log.error("generateCode error", e);
            return fail(e.getMessage());
        }
    }
}
