package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class InviteNewActivityRewardDto {
    /**
     * 是否奖励积分
     */
    @JsonProperty(value = "HasRewardBonus")
    private boolean hasRewardBonus ;

    /**
     * 奖励积分数
     */
    @JsonProperty(value = "RewardBonus")
    private int rewardBonus ;

    /**
     * 是否奖励券
     */
    @JsonProperty(value = "HasRewardCoupon")
    private boolean hasRewardCoupon ;

    /**
     * 奖励券列表
     */
    @JsonProperty(value = "CouponRuleList")
    private List<PutInCouponDto> couponRuleList ;

    /**
     * 奖励游戏机会
     */
    @JsonProperty(value = "HasRewardGame")
    private boolean hasRewardGame ;

    /**
     * 游戏
     */
    @JsonProperty(value = "RewardGameList")
    private List<RewardGameDto> RewardGameList ;

    /// <summary>
    /// 数量
    /// </summary>
    @JsonProperty(value = "Count")
    private int count ;

    /// <summary>
    /// 奖励上限
    /// </summary>
    @JsonProperty(value = "RewardUpperLimit")
    private Integer rewardUpperLimit ;

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public int getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(int rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public boolean isHasRewardCoupon() {
        return hasRewardCoupon;
    }

    public void setHasRewardCoupon(boolean hasRewardCoupon) {
        this.hasRewardCoupon = hasRewardCoupon;
    }

    public List<PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public boolean isHasRewardGame() {
        return hasRewardGame;
    }

    public void setHasRewardGame(boolean hasRewardGame) {
        this.hasRewardGame = hasRewardGame;
    }

    public List<RewardGameDto> getRewardGameList() {
        return RewardGameList;
    }

    public void setRewardGameList(List<RewardGameDto> rewardGameList) {
        RewardGameList = rewardGameList;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public Integer getRewardUpperLimit() {
        return rewardUpperLimit;
    }

    public void setRewardUpperLimit(Integer rewardUpperLimit) {
        this.rewardUpperLimit = rewardUpperLimit;
    }
}
