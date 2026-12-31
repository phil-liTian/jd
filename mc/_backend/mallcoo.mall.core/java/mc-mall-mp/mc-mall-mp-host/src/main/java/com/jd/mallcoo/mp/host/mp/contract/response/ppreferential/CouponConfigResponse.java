package com.jd.mallcoo.mp.host.mp.contract.response.ppreferential;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

/**
 * 优惠券配置响应
 */
@Data
@Schema(description = "优惠券配置响应")
public class CouponConfigResponse {

    @Schema(description = "配置数据")
    private Map<String, Object> config;
}
