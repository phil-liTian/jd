package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 用户风险类型变更 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserRiskTypeChangeApiEvent extends BaseApiMsg {
    /**
     * 用户id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户风险类型，即用户黑白名单类型
     */
    @JsonProperty("RiskType")
    private Integer riskType;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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
