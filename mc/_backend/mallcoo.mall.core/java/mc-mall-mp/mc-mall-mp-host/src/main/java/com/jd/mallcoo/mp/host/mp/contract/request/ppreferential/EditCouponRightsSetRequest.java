package com.jd.mallcoo.mp.host.mp.contract.request.ppreferential;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置券优惠规则请求
 */
@Data
@Schema(description = "设置券优惠规则请求")
public class EditCouponRightsSetRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("CouponType")
    @Schema(description = "券类型")
    private Integer couponType;

    @JsonProperty("ConfigData")
    @Schema(description = "配置数据")
    private String configData;
}
