package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 批量修改状态请求DTO
 * 对应 RestaurantController.ChangeStatusBatch
 *
 * @author mallcoo
 */
@Data
@Schema(description = "批量修改状态请求")
public class ChangeStatusBatchRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户ID列表（逗号分隔）", example = "10001,10002,10003")
    private String shopIds;

    @Schema(description = "状态", example = "true")
    private Boolean status;

    @Schema(description = "项目ID", example = "1")
    private Integer itemID;
}
