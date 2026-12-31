package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改状态请求DTO
 * 对应 RestaurantController.ChangeStatus
 *
 * @author mallcoo
 */
@Data
@Schema(description = "修改状态请求")
public class ChangeStatusRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户ID", example = "10001")
    private Long shopId;

    @Schema(description = "状态", example = "true")
    private Boolean status;

    @Schema(description = "项目ID（1-排号，2-VIP排号，3-订座，4-点菜）", example = "1")
    private Integer itemID;
}
