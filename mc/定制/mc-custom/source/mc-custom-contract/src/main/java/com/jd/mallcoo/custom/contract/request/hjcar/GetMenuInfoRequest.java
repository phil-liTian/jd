package com.jd.mallcoo.custom.contract.request.hjcar;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetMenuInfoRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "套餐ID")
    private String ruleID;

    public String getRuleID() {
        return ruleID;
    }

    public void setRuleID(String ruleID) {
        this.ruleID = ruleID;
    }
}
