package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class GetMallExtentionConfigDto implements Serializable {

    @JsonProperty("id")
    private String id;

    @JsonProperty("mallID")
    private Long mallId;

    @JsonProperty("configKey")
    private String configKey;

    @JsonProperty("configValue")
    private String configValue;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getConfigKey() {
        return configKey;
    }

    public void setConfigKey(String configKey) {
        this.configKey = configKey;
    }

    public String getConfigValue() {
        return configValue;
    }

    public void setConfigValue(String configValue) {
        this.configValue = configValue;
    }
}
