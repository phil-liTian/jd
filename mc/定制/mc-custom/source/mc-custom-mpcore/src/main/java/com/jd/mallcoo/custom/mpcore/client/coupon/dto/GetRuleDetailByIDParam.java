package com.jd.mallcoo.custom.mpcore.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 根据券模板ID获取其对应的券模板详细信息 接口入参DTO
 */
public class GetRuleDetailByIDParam {
    /**
     * 券模板ID
     */
    @JsonProperty("RuleID")
    private Long ruleID;

    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }
}