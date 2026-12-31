package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Collections;
import java.util.List;

/**
 * 后台发券任务分页响应（V2）
 */
@Data
@Schema(description = "后台发券任务分页响应（V2）")
public class MPPutInCouponV2ListResponse {

    @Schema(description = "列表")
    private List<MPPutInCouponV2ListItemDTO> list = Collections.emptyList();

    @Schema(description = "总数量")
    private long total;
}
