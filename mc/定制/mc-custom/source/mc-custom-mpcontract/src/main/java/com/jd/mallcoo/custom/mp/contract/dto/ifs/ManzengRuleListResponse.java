package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class ManzengRuleListResponse extends BaseDto {

    private Long ibrId;
    private String configName;

    public Long getIbrId() {
        return ibrId;
    }

    public void setIbrId(Long ibrId) {
        this.ibrId = ibrId;
    }

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }
}
