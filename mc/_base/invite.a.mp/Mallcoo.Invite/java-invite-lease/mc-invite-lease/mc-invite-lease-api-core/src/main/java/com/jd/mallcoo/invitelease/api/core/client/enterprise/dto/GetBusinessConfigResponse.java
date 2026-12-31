package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 获取企微配置响应
 * 对应 C# GetBusinessConfigResponse
 */
public class GetBusinessConfigResponse extends BusinessConfigBaseResponse {
    
    /**
     * 企微配置信息
     */
    @JsonProperty("data")
    private GetBusinessConfigModel data;

    public GetBusinessConfigModel getData() {
        return data;
    }

    public void setData(GetBusinessConfigModel data) {
        this.data = data;
    }
}