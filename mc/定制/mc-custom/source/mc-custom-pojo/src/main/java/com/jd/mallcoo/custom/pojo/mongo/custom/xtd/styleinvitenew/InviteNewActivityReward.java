package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class InviteNewActivityReward {

    /**
     * 是否奖励积分
     */
    @Field(value = "HasRewardBonus")
    private boolean hasRewardBonus ;

    /**
     * 奖励积分数
     */
    @Field(value = "RewardBonus")
    private int rewardBonus ;

    /**
     * 是否奖励券
     */
    @Field(value = "HasRewardCoupon")
    private boolean hasRewardCoupon ;

    /**
     * 奖励券列表
     */
    @Field(value = "CouponRuleList")
    private List<PutInCoupon> couponRuleList ;

    /**
     * 奖励游戏机会
     */
    @Field(value = "HasRewardGame")
    private boolean hasRewardGame ;

    /**
     * 游戏
     */
    @Field(value = "RewardGameList")
    private List<RewardGame> RewardGameList ;

    /**
     * 数量
     */
    @Field(value = "Count")
    private int count ;

    /**
     * 奖励上限
     */
    @Field(value = "RewardUpperLimit")
    private Long rewardUpperLimit ;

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

    public List<PutInCoupon> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCoupon> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public boolean isHasRewardGame() {
        return hasRewardGame;
    }

    public void setHasRewardGame(boolean hasRewardGame) {
        this.hasRewardGame = hasRewardGame;
    }

    public List<RewardGame> getRewardGameList() {
        return RewardGameList;
    }

    public void setRewardGameList(List<RewardGame> rewardGameList) {
        RewardGameList = rewardGameList;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public Long getRewardUpperLimit() {
        return rewardUpperLimit;
    }

    public void setRewardUpperLimit(Long rewardUpperLimit) {
        this.rewardUpperLimit = rewardUpperLimit;
    }
}
