package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-13
 */
public class MallCardSettingGetRequest {

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 是否展示在前端不展示的配置
     */
    @JsonProperty("IncludeUnDiplay")
    private  boolean includeUnDisplay;

    public boolean isIncludeUnDisplay() {
        return includeUnDisplay;
    }

    public void setIncludeUnDisplay(boolean includeUnDisplay) {
        this.includeUnDisplay = includeUnDisplay;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
