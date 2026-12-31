package com.jd.mallcoo.custom.mp.contract.request.xhj;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class IntegralDeductionRuleRequest extends BasePageRequest {


    /**
     * 抵扣规则ID
     */
    private Long ruleID;

    /**
     * 规则活动名称
     */
    private String activityName;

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

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
