package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发券信息
 */
@Data
public class DeliveryCouponInfo {

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    @JsonProperty("CouponPutId")
    private Long couponPutId;

    /**
     * 卡券Id
     */
    @Schema(description = "卡券Id")
    @JsonProperty("CouponId")
    private Long couponId;
}
