package com.jd.mallcoo.mp.host.mp.contract.request.ppreferential;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置优惠券配置状态请求
 */
@Data
@Schema(description = "设置优惠券配置状态请求")
public class SetDiscountSetRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    private String orderRecord;
}
