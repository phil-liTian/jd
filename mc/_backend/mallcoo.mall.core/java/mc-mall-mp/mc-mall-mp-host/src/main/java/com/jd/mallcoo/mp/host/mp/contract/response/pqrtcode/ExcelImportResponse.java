package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.host.mp.controller.pqr.PQRTCodeController;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 导入投放点响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "导入投放点响应")
public class ExcelImportResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String message;

    @Schema(description = "导入数据列表")
    private List<PQRTCodeController.DeliveryImportModel> data;
}
