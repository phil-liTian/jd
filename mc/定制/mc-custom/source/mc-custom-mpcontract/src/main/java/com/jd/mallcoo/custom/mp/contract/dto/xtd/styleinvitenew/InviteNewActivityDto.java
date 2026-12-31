package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class InviteNewActivityDto extends  BaseInviteNewActivityDto{
    @JsonProperty(value = "Coupons")
    private List<InviteNewActivityCouponDto> coupons;

    //region 领取奖励
    /**
     * 领取奖励
     */
    @JsonProperty(value = "ReceiveReward")
    public InviteNewActivityRewardDto receiveReward;
    //endregion
    //region 核销奖励
    /**
     * 领取奖励
     */
    @JsonProperty(value = "WriteOffReward")
    public InviteNewActivityRewardDto writeOffReward;
    //endregion

    public List<InviteNewActivityCouponDto> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<InviteNewActivityCouponDto> coupons) {
        this.coupons = coupons;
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
}
