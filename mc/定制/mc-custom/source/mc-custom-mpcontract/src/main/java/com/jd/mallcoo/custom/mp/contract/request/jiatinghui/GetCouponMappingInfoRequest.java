package com.jd.mallcoo.custom.mp.contract.request.jiatinghui;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class GetCouponMappingInfoRequest extends BasePageRequest {


    /**
     * 券ID
     */
    private Long ruleID;

    /**
     * 券名称
     */
    private String name;

    /**
     * 券ID
     */
    private Long refRuleID;

    /**
     * 券名称
     */
    private String refName;


    /**
     * 状态
     */
    private Integer status;

    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(Long refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
