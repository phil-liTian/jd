package com.jd.mallcoo.mp.host.mp.contract.response.ppreferential;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券优惠核心配置响应
 */
@Data
@Schema(description = "券优惠核心配置响应")
public class CouponDeductionResponse {

    @Schema(description = "商场ID")
    private Long mallId;
}
