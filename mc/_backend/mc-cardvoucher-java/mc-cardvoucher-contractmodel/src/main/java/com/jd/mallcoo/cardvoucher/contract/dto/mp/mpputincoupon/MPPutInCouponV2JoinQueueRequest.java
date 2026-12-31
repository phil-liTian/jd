package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 确认投放（加入投放队列）请求（V2）
 */
@Data
@Schema(description = "确认投放请求（V2）")
public class MPPutInCouponV2JoinQueueRequest {

    @Schema(description = "后台发券任务ID", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long id;
}
