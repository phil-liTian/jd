package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券详情查询请求（V2）
 */
@Data
@Schema(description = "后台发券详情查询请求（V2）")
public class MPPutInCouponV2DetailRequest {

    @Schema(description = "任务ID", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long id;
}
