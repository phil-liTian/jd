package com.jd.paas.custom.service.core.client.custom.dto;

import java.io.Serializable;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class GetMallExtentionConfigRequest implements Serializable {
    public GetMallExtentionConfigRequest(String configKey, Long mallID) {
        ConfigKey = configKey;
        MallID = mallID;
    }
    public GetMallExtentionConfigRequest(Long mallID, String configKey) {
        ConfigKey = configKey;
        MallID = mallID;
    }

    private String ConfigKey;

    private Long MallID;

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
}
