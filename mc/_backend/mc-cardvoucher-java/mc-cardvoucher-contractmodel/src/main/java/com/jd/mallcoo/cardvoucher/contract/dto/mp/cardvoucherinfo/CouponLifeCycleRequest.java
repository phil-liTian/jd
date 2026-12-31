package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券生命周期查询请求
 */
@Data
@Schema(description = "券生命周期查询请求")
public class CouponLifeCycleRequest {

    @Schema(description = "券ID")
    private Long couponID;
}
