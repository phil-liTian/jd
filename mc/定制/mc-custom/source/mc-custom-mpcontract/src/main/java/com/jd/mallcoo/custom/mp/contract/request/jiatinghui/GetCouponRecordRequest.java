package com.jd.mallcoo.custom.mp.contract.request.jiatinghui;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class GetCouponRecordRequest extends BasePageRequest {


    private Integer ruleID;
    private String name;

    private String refRuleID;
    private String refName;

    /**
     * 手机号
     */
    private String mobile;

    private Integer status;

    public Integer getRuleID() {
        return ruleID;
    }

    public void setRuleID(Integer ruleID) {
        this.ruleID = ruleID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(String refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
