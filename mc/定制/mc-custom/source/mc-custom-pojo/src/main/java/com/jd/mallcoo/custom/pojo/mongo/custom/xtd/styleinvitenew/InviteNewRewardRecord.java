package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-15
 */
@Document(collection = "XTDInviteNewRewardRecord")
public class InviteNewRewardRecord extends BaseIDEntity {
    /**
     * 1：分享
     * 2：核销
     */
    @Field(value = "Type")
    private int type;
    /**
     * 活动ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 活动ID
     */
    @Field(value = "ActivityId")
    private long activityId;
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
     * 奖励结果
     * 0：待领取
     * 1：成功
     * -1：失败
     */
    @Field(value = "RewardBonusStatus")
    private int rewardBonusStatus;
    /**
     * 奖励备注
     */
    @Field(value = "RewardBonusRemark")
    private String rewardBonusRemarks;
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
     * 奖励结果
     * 0：待领取
     * 1：成功
     * -1：失败
     */
    @Field(value = "RewardCouponStatus")
    private int rewardCouponStatus;
    /**
     * 奖励备注
     */
    @Field(value = "RewardCouponRemark")
    private String rewardCouponRemarks;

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
     * 奖励结果
     * 0：待领取
     * 1：成功
     * -1：失败
     */
    @Field(value = "RewardGameStatus")
    private int rewardGameStatus;
    /**
     * 奖励备注
     */
    @Field(value = "RewardGameRemark")
    private String rewardGameRemarks;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getRewardBonusStatus() {
        return rewardBonusStatus;
    }

    public void setRewardBonusStatus(int rewardBonusStatus) {
        this.rewardBonusStatus = rewardBonusStatus;
    }

    public String getRewardBonusRemarks() {
        return rewardBonusRemarks;
    }

    public void setRewardBonusRemarks(String rewardBonusRemarks) {
        this.rewardBonusRemarks = rewardBonusRemarks;
    }

    public int getRewardCouponStatus() {
        return rewardCouponStatus;
    }

    public void setRewardCouponStatus(int rewardCouponStatus) {
        this.rewardCouponStatus = rewardCouponStatus;
    }

    public String getRewardCouponRemarks() {
        return rewardCouponRemarks;
    }

    public void setRewardCouponRemarks(String rewardCouponRemarks) {
        this.rewardCouponRemarks = rewardCouponRemarks;
    }

    public int getRewardGameStatus() {
        return rewardGameStatus;
    }

    public void setRewardGameStatus(int rewardGameStatus) {
        this.rewardGameStatus = rewardGameStatus;
    }

    public String getRewardGameRemarks() {
        return rewardGameRemarks;
    }

    public void setRewardGameRemarks(String rewardGameRemarks) {
        this.rewardGameRemarks = rewardGameRemarks;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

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
}
