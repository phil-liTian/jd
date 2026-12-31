package com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券码异步导出任务创建请求
 */
@Data
@Schema(description = "券码异步导出任务创建请求")
public class CouponCodeExportCreateRequest {

    @Schema(description = "券模板ID", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long ruleID;

    @Schema(description = "导出（发券）数量，1~1000000", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer exportCount;
}
