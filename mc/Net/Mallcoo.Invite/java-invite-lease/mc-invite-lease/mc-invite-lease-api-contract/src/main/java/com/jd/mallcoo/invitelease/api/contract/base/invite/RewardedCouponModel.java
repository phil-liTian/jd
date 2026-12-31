package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

@Data
@Schema(description = "奖励券")
public class RewardedCouponModel {
    /**
     * 规则ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "规则ID")
    private Long ruleID;

    /**
     * 投放ID
     */
    @JsonProperty("PutID")
    @Schema(description = "投放ID")
    private Long putID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 奖励数量
     */
    @JsonProperty("Count")
    @Schema(description = "奖励数量")
    private Integer count;

    /**
     * 券
     */
    @JsonProperty("CouponList")
    @Schema(description = "券")
    private List<CouponModel> couponList;
}