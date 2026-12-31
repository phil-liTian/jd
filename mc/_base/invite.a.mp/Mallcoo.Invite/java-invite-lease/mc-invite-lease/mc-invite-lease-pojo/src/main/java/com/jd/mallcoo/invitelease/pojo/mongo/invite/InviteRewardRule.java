package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.util.List;

/**
 * 邀请阶段奖励规则
 * @author mallcoo
 */
public class InviteRewardRule {
    
    /**
     * 阶梯邀请奖励规则编号
     */
    @Field("InviteRewardRuleNo")
    private String inviteRewardRuleNo;
    
    /**
     * 是否奖励积分
     */
    @Field("IsRewardBonus")
    private boolean hasRewardBonus;
    
    /**
     * 奖励积分数
     */
    @Field("RewardBonus")
    private Integer rewardBonus;
    
    /**
     * 是否奖励券
     */
    @Field("IsRewardCoupon")
    private boolean isRewardCoupon;
    
    /**
     * 奖励券列表
     */
    @Field("CouponRuleList")
    private List<PutInCoupon> couponRuleList;
    
    /**
     * 奖励游戏机会
     */
    @Field("IsRewardGame")
    private boolean isRewardGame;
    
    /**
     * 游戏
     */
    @Field("RewardGameList")
    private List<RewardGame> rewardGameList;
    
    /**
     * 是否有团购机会
     */
    @Field("IsRewardTuan")
    private boolean isRewardTuan;
    
    /**
     * 团购
     */
    @Field("RewardTuanList")
    private List<Tuan> rewardTuanList;
    
    /**
     * 是否有满赠机会
     */
    @Field("IsRewardManZeng")
    private boolean isRewardManZeng;
    
    /**
     * 满赠
     */
    @Field("RewardManZengList")
    private List<ManZeng> rewardManZengList;
    
    /**
     * 邀请次数
     */
    @Field("InvitingCount")
    private Integer invitingCount;
    
    /**
     * 奖励上限
     */
    @Field("RewardUpperLimit")
    private Integer rewardUpperLimit;
    
    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    public String getInviteRewardRuleNo() {
        return inviteRewardRuleNo;
    }

    public void setInviteRewardRuleNo(String inviteRewardRuleNo) {
        this.inviteRewardRuleNo = inviteRewardRuleNo;
    }

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }

    public void setRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public List<PutInCoupon> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCoupon> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public boolean isRewardGame() {
        return isRewardGame;
    }

    public void setRewardGame(boolean rewardGame) {
        isRewardGame = rewardGame;
    }

    public List<RewardGame> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardGame> rewardGameList) {
        this.rewardGameList = rewardGameList;
    }

    public boolean isRewardTuan() {
        return isRewardTuan;
    }

    public void setRewardTuan(boolean rewardTuan) {
        isRewardTuan = rewardTuan;
    }

    public List<Tuan> getRewardTuanList() {
        return rewardTuanList;
    }

    public void setRewardTuanList(List<Tuan> rewardTuanList) {
        this.rewardTuanList = rewardTuanList;
    }

    public boolean isRewardManZeng() {
        return isRewardManZeng;
    }

    public void setRewardManZeng(boolean rewardManZeng) {
        isRewardManZeng = rewardManZeng;
    }

    public List<ManZeng> getRewardManZengList() {
        return rewardManZengList;
    }

    public void setRewardManZengList(List<ManZeng> rewardManZengList) {
        this.rewardManZengList = rewardManZengList;
    }

    public Integer getInvitingCount() {
        return invitingCount;
    }

    public void setInvitingCount(Integer invitingCount) {
        this.invitingCount = invitingCount;
    }

    public Integer getRewardUpperLimit() {
        return rewardUpperLimit;
    }

    public void setRewardUpperLimit(Integer rewardUpperLimit) {
        this.rewardUpperLimit = rewardUpperLimit;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}