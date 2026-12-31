package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.InviteNewActivityRewardDto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
public class updateInviteNewActivityRequest extends BaseMallIDRequest {
    /**
     * id
     */
    @JsonProperty(value = "ID")
    private long id;
    /**
     * 活动名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    private String background;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    private List<String> pictures;
    /**
     * 规则
     */
    @JsonProperty(value = "Rule")
    private String rule;
    /**
     * 列表图
     */
    @JsonProperty(value = "MainPicture")
    private String mainPicture;

    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;
    ///**
    // * 券
    // */
    //@JsonProperty(value = "Coupons")
    //private List<InviteNewActivityCouponDto> coupons;
    //region 领取奖励
    /**
     * 领取奖励
     */
    @JsonProperty(value = "ReceiveReward")
    private InviteNewActivityRewardDto receiveReward;
    //endregion
    //region 核销奖励
    /**
     * 领取奖励
     */
    @JsonProperty(value = "WriteOffReward")
    private InviteNewActivityRewardDto writeOffReward;
    //endregion
    //
    //public List<InviteNewActivityCouponDto> getCoupons() {
    //    return coupons;
    //}
    //
    //public void setCoupons(List<InviteNewActivityCouponDto> coupons) {
    //    this.coupons = coupons;
    //}

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public InviteNewActivityRewardDto getReceiveReward() {
        return receiveReward;
    }

    public void setReceiveReward(InviteNewActivityRewardDto receiveReward) {
        this.receiveReward = receiveReward;
    }

    public InviteNewActivityRewardDto getWriteOffReward() {
        return writeOffReward;
    }

    public void setWriteOffReward(InviteNewActivityRewardDto writeOffReward) {
        this.writeOffReward = writeOffReward;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }

    public String getMainPicture() {
        return mainPicture;
    }

    public void setMainPicture(String mainPicture) {
        this.mainPicture = mainPicture;
    }
}
