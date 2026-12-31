package com.jd.mallcoo.custom.mp.contract.dto.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class ApplicationCopyRequest extends BaseMallIDRequest {

    private Long applicationId;

    private Long userGroupId;
    private Long monthlyRuleId;
    private String userGroup;
    private String monthlyRule;

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public Long getUserGroupId() {
        return userGroupId;
    }

    public void setUserGroupId(Long userGroupId) {
        this.userGroupId = userGroupId;
    }

    public Long getMonthlyRuleId() {
        return monthlyRuleId;
    }

    public void setMonthlyRuleId(Long monthlyRuleId) {
        this.monthlyRuleId = monthlyRuleId;
    }

    public Long getApplicationId() {
        return applicationId;
    }

    public void setApplicationId(Long applicationId) {
        this.applicationId = applicationId;
    }
}
