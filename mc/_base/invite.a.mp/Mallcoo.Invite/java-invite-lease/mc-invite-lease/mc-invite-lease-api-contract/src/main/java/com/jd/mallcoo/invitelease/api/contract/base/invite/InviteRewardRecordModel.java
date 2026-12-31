package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请奖励记录模型")
public class InviteRewardRecordModel {
    /**
     * 奖励类型
     */
    @JsonProperty("Type")
    @Schema(description = "奖励类型")
    private Integer type;

    /**
     * ItemID
     */
    @JsonProperty("ItemID")
    @Schema(description = "ItemID")
    private Long itemID;

    /**
     * 奖励积分数
     */
    @JsonProperty("RewardBonus")
    @Schema(description = "奖励积分数")
    private Integer rewardBonus;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 规则ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "规则ID")
    private Long ruleID;

    /**
     * 券投放ID
     */
    @JsonProperty("PutID")
    @Schema(description = "券投放ID")
    private Long putID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private String enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("ExpiredTime")
    @Schema(description = "过期时间")
    private String expiredTime;

    /**
     * 发放奖励时间
     */
    @JsonProperty("RewardTime")
    @Schema(description = "发放奖励时间")
    private String rewardTime;

    /**
     * 游戏机会地址
     */
    @JsonProperty("Url")
    @Schema(description = "游戏机会地址")
    private String url;
}