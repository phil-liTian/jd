package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class SearchRewardRequest extends BasePageRequestV2 {
    private String configName;

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }
}
