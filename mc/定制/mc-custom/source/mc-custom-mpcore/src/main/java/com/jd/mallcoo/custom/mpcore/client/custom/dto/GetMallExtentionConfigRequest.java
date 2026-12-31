package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import java.io.Serializable;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class GetMallExtentionConfigRequest implements Serializable {

    private String ConfigKey;

    private Long MallID;

    public GetMallExtentionConfigRequest(String configKey, Long mallID) {
        this.ConfigKey = configKey;
        this.MallID = mallID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getConfigKey() {
        return ConfigKey;
    }

    public void setConfigKey(String configKey) {
        ConfigKey = configKey;
    }

    public GetMallExtentionConfigRequest() {
    }
}
