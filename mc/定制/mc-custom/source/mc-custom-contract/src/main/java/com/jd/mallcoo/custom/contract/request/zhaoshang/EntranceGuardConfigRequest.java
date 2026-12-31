package com.jd.mallcoo.custom.contract.request.zhaoshang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
public class EntranceGuardConfigRequest extends BaseMallIDRequest {
    /**
     * 配置ID
     */
    @JsonProperty("ConfigId")
    private long configId;

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
    }
}
