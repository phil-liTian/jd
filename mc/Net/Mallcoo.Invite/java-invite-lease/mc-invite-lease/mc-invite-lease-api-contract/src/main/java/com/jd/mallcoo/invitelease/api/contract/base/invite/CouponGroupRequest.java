package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取领券组请求信息
 */
@Data
@Schema(description = "获取领券组请求")
class CouponGroupRequest {
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    /**
     * 券投放渠道 27:积分投放  28:现金投放
     */
    @JsonProperty("CouponChannel")
    @Schema(description = "券投放渠道 27:积分投放  28:现金投放")
    private Long couponChannel;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID;
    }
}