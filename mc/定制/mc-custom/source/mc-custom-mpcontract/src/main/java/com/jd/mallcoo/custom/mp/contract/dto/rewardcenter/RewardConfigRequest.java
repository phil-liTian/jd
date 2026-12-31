package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class RewardConfigRequest extends BasePageRequestV2 {

    private Long orderId;
    private String mobile;
    private Long rewardConfigId;
    private Integer rewardType;

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getRewardConfigId() {
        return rewardConfigId;
    }

    public void setRewardConfigId(Long rewardConfigId) {
        this.rewardConfigId = rewardConfigId;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }
}
