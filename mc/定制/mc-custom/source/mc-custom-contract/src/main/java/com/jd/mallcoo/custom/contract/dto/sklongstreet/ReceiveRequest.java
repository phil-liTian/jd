package com.jd.mallcoo.custom.contract.dto.sklongstreet;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class ReceiveRequest extends BaseUserIdRequest {
    private Long configId;
    private String ruleId;

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getRuleId() {
        return ruleId;
    }

    public void setRuleId(String ruleId) {
        this.ruleId = ruleId;
    }
}
