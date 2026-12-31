package com.jd.mallcoo.crm.message.mq;

/**
 * 用户风险类型变更 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserRiskTypeChangeMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户风险类型，即用户黑白名单类型
     */
    private Integer riskType;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getRiskType() {
        return riskType;
    }

    public void setRiskType(Integer riskType) {
        this.riskType = riskType;
    }
}
