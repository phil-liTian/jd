package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 企微查询商场开通权限请求参数
 * 对应 C# GetBusinessConfigRequest
 */
public class GetBusinessConfigRequest {
    
    /**
     * 配置id
     */
    @JsonProperty("businessConfigId")
    private Long businessConfigId;

    public Long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(Long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }
}