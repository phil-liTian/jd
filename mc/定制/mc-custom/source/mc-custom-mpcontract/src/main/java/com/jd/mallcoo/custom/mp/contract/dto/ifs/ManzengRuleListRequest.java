package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class ManzengRuleListRequest extends BasePageRequestV2 {
   private String configName;
   private Long ibrId;

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public Long getIbrId() {
        return ibrId;
    }

    public void setIbrId(Long ibrId) {
        this.ibrId = ibrId;
    }
}
