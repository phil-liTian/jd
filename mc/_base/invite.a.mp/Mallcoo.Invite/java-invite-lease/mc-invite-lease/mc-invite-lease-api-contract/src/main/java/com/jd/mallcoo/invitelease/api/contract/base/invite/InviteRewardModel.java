package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

@Data
@Schema(description = "邀请奖励模型")
public class InviteRewardModel {
    /**
     * 是否奖励积分
     */
    @JsonProperty("IsRewardBonus")
    @Schema(description = "是否奖励积分")
    private boolean hasRewardBonus;

    /**
     * 奖励积分数
     */
    @JsonProperty("RewardBonus")
    @Schema(description = "奖励积分数")
    private Integer rewardBonus;

    /**
     * 是否奖励券
     */
    @JsonProperty("IsRewardCoupon")
    @Schema(description = "是否奖励券")
    private Boolean isRewardCoupon;

    /**
     * 奖励券列表
     */
    @JsonProperty("RewardCouponList")
    @Schema(description = "奖励券列表")
    private List<RewardedCouponModel> rewardCouponList;

    /**
     * 奖励游戏机会
     */
    @JsonProperty("IsRewardGame")
    @Schema(description = "奖励游戏机会")
    private Boolean isRewardGame;

    /**
     * 奖励游戏
     */
    @JsonProperty("RewardGameList")
    @Schema(description = "奖励游戏")
    private List<RewardedGameModel> rewardGameList;
}