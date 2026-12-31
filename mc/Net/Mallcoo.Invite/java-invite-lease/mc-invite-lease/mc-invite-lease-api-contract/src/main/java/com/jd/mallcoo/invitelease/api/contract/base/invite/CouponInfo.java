package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券信息
 */
@Data
@Schema(description = "券信息")
class CouponInfo {
    /**
     * 券投放规则 ID
     */
    @JsonProperty("CouponRulesID")
    @Schema(description = "券投放规则 ID")
    private Long couponRulesID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券别名
     */
    @JsonProperty("SubName")
    @Schema(description = "券别名")
    private String subName;

    /**
     * 投放量
     */
    @JsonProperty("PutInCount")
    @Schema(description = "投放量")
    private Integer putInCount;

    /**
     * 剩余量
     */
    @JsonProperty("RemainCount")
    @Schema(description = "剩余量")
    private Integer remainCount;

    /**
     * 券Icon
     */
    @JsonProperty("Icon")
    @Schema(description = "券Icon")
    private String icon;

    /**
     * 限定用户领取数量 0:不限定
     */
    @JsonProperty("RewardCount")
    @Schema(description = "限定用户领取数量 0:不限定")
    private Integer rewardCount;

    /**
     * 已领取数量
     */
    @JsonProperty("ReceivedCount")
    @Schema(description = "已领取数量")
    private Integer receivedCount;

    /**
     * 券投放ID
     */
    @JsonProperty("PutID")
    @Schema(description = "券投放ID")
    private Long putID;

    /**
     * 券ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券ID")
    private Long ruleID;
}