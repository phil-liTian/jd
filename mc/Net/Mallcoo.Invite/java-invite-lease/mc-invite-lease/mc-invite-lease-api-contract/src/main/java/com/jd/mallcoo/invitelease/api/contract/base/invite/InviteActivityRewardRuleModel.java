package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 邀请阶段奖励规则
 */
@Data
@Schema(description = "邀请阶段奖励规则")
public class InviteActivityRewardRuleModel {
    /**
     * 阶梯邀请奖励规则编号
     */
    @JsonProperty("InviteRewardRuleNo")
    @Schema(description = "阶梯邀请奖励规则编号")
    private String inviteRewardRuleNo;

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
    @JsonProperty("CouponRuleList")
    @Schema(description = "奖励券列表")
    private List<PutInCouponModel> couponRuleList;

    /**
     * 奖励游戏机会
     */
    @JsonProperty("IsRewardGame")
    @Schema(description = "奖励游戏机会")
    private Boolean isRewardGame;

    /**
     * 游戏
     */
    @JsonProperty("RewardGameList")
    @Schema(description = "游戏")
    private List<RewardGameModel> rewardGameList;

    /**
     * 是否有团购机会
     */
    @JsonProperty("IsRewardTuan")
    @Schema(description = "是否有团购机会")
    private Boolean isRewardTuan;

    /**
     * 团购
     */
    @JsonProperty("RewardTuanList")
    @Schema(description = "团购")
    private List<TuanModel> rewardTuanList;

    /**
     * 是否有满赠机会
     */
    @JsonProperty("IsRewardManZeng")
    @Schema(description = "是否有满赠机会")
    private Boolean isRewardManZeng;

    /**
     * 满赠
     */
    @JsonProperty("RewardManZengList")
    @Schema(description = "满赠")
    private List<ManZengModel> rewardManZengList;

    /**
     * 邀请次数
     */
    @JsonProperty("InvitingCount")
    @Schema(description = "邀请次数")
    private Integer invitingCount;

    /**
     * 奖励上限
     */
    @JsonProperty("RewardUpperLimit")
    @Schema(description = "奖励上限")
    private Integer rewardUpperLimit;

    /**
     * 券奖励完了
     */
    @JsonProperty("IsOver")
    @Schema(description = "券奖励完了")
    private Boolean isOver;
}