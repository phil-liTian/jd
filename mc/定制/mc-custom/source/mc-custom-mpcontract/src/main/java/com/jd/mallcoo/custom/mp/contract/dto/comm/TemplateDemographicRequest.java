package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class TemplateDemographicRequest extends BaseMallIDRequest {
    private String day;
    private Long configId;

    public String getDay() {
        return day;
    }

    public void setDay(String day) {
        this.day = day;
    }

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }
}
