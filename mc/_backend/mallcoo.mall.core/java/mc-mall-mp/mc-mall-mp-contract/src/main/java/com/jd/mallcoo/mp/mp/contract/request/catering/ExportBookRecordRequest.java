package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 导出订座记录请求DTO
 * 对应 RestaurantController.ExportBookRecordData
 *
 * @author mallcoo
 */
@Data
@Schema(description = "导出订座记录请求")
public class ExportBookRecordRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户ID", example = "10001")
    private Long shopID = 0L;

    @Schema(description = "用户ID", example = "user123")
    private String userId;

    @Schema(description = "开始日期")
    private LocalDateTime startDate;

    @Schema(description = "结束日期")
    private LocalDateTime endDate;

    @Schema(description = "状态", example = "1")
    private Integer status;
}
