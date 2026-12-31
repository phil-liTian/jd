package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 邀请阶段奖励规则DTO
 * @author mallcoo
 */
@Schema(description = "邀请阶段奖励规则DTO")
public class InviteRewardRuleModelDto extends BaseDTO {

    @Schema(description = "阶梯邀请奖励规则编号")
    @JsonProperty("InviteRewardRuleNo")
    private String inviteRewardRuleNo;

    @Schema(description = "是否奖励积分")
    @JsonProperty("IsRewardBonus")
    private boolean hasRewardBonus;

    @Schema(description = "奖励积分数")
    @JsonProperty("RewardBonus")
    private Integer rewardBonus;

    @Schema(description = "是否奖励券")
    @JsonProperty("IsRewardCoupon")
    private boolean isRewardCoupon;

    @Schema(description = "奖励券列表")
    @JsonProperty("CouponRuleList")
    private List<PutInCouponDto> couponRuleList;

    @Schema(description = "奖励游戏机会")
    @JsonProperty("IsRewardGame")
    private boolean isRewardGame;

    @Schema(description = "游戏")
    @JsonProperty("RewardGameList")
    private List<RewardGameDto> rewardGameList;

    @Schema(description = "是否有团购机会")
    @JsonProperty("IsRewardTuan")
    private boolean isRewardTuan;

    @Schema(description = "团购")
    @JsonProperty("RewardTuanList")
    private List<TuanDto> rewardTuanList;

    @Schema(description = "是否有满赠机会")
    @JsonProperty("IsRewardManZeng")
    private boolean isRewardManZeng;

    @Schema(description = "满赠")
    @JsonProperty("RewardManZengList")
    private List<ManZengDto> rewardManZengList;

    @Schema(description = "邀请次数")
    @JsonProperty("InvitingCount")
    private Integer invitingCount;

    @Schema(description = "奖励上限")
    @JsonProperty("RewardUpperLimit")
    private Integer rewardUpperLimit;

    @Schema(description = "状态")
    @JsonProperty("Status")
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


    public List<PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }


    public List<RewardGameDto> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardGameDto> rewardGameList) {
        this.rewardGameList = rewardGameList;
    }

    public List<TuanDto> getRewardTuanList() {
        return rewardTuanList;
    }

    public void setRewardTuanList(List<TuanDto> rewardTuanList) {
        this.rewardTuanList = rewardTuanList;
    }

    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }

    public void setRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public boolean isRewardGame() {
        return isRewardGame;
    }

    public void setRewardGame(boolean rewardGame) {
        isRewardGame = rewardGame;
    }

    public boolean isRewardTuan() {
        return isRewardTuan;
    }

    public void setRewardTuan(boolean rewardTuan) {
        isRewardTuan = rewardTuan;
    }

    public boolean isRewardManZeng() {
        return isRewardManZeng;
    }

    public void setRewardManZeng(boolean rewardManZeng) {
        isRewardManZeng = rewardManZeng;
    }

    public List<ManZengDto> getRewardManZengList() {
        return rewardManZengList;
    }

    public void setRewardManZengList(List<ManZengDto> rewardManZengList) {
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