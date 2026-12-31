package com.jd.mallcoo.custom.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class DistributeRewardRequest extends BaseUserIdRequest {
    /**
     * 奖励配置id
     */
    private Long id;
    private Double customPoint;
    /**
     * 发放类型
     * 0：默认全部发放
     * 1：积分
     * 2：券
     */
    private Integer rewardType;
    private String mobile;
    private String cardNo;
    /**
     * 奖励唯一标识
     */
    private String refId;

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getRewardType() {
        if (rewardType == null) {
            rewardType = 0;
        }
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Double getCustomPoint() {
        return customPoint;
    }

    public void setCustomPoint(Double customPoint) {
        this.customPoint = customPoint;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
