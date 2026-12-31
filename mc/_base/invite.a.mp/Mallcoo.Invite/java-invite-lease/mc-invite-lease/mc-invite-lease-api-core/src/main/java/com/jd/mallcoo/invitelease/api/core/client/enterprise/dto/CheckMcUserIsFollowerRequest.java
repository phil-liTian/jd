package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 企微查询商场开通权限请求参数
 * 对应 C# CheckMcUserIsFollowerRequest
 */
public class CheckMcUserIsFollowerRequest extends GetBusinessConfigRequest {
    
    /**
     * 猫酷用户ID
     */
    @JsonProperty("mcUserId")
    private Long mcUserId;

    public Long getMcUserId() {
        return mcUserId;
    }

    public void setMcUserId(Long mcUserId) {
        this.mcUserId = mcUserId;
    }
}