package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取领券投放信息
 */
@Data
@Schema(description = "获取领券投放信息")
class ReceiveCouponRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    /**
     * 领取券的规则ID
     */
    @JsonProperty("CouponRulesID")
    @Schema(description = "领取券的规则ID")
    private Long couponRulesID;

    /**
     * 券组ID
     */
    @JsonProperty("CouponGroupID")
    @Schema(description = "券组ID")
    private Long couponGroupID;

    /**
     * 卡组ID
     */
    @JsonProperty("CardID")
    @Schema(description = "卡组ID")
    private Long cardID;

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