package com.jdd.mallcoo.risk.control.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
@ApiModel
public class RiskBlacklistRuleRequest {
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "规则ID", required = true)
    private Long ruleId;

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }
}
