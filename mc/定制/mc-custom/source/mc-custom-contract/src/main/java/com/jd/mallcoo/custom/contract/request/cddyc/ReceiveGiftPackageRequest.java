package com.jd.mallcoo.custom.contract.request.cddyc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class ReceiveGiftPackageRequest extends BaseMallIDRequest {
    /**
     * 规则编码
     */
    @ApiModelProperty(value = "规则编码")
    @JsonProperty("RuleNo")
    private String ruleNo;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }
}
