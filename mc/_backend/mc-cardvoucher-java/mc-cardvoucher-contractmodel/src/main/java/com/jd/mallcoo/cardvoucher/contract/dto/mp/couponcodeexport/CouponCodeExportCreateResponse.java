package com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券码异步导出任务创建响应。
 * 成功/失败由 Controller 用 {@code BizResult} 包裹，此处仅承载新建任务ID。
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@Schema(description = "券码异步导出任务创建响应")
public class CouponCodeExportCreateResponse {

    @Schema(description = "新建的券码导出任务ID")
    private Long taskId;
}
