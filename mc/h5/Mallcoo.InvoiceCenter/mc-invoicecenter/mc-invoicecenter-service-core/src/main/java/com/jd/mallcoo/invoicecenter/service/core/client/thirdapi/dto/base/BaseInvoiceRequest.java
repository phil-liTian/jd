package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 14:13
 * @desc : 文件描述
 */
public class BaseInvoiceRequest {
    /**
     * 用户ID
     */
    @JsonProperty("mid")
    public long mid;

    /**
     * 应用ID
     */
    @JsonProperty("appId")
    public String appId;

    /**
     * 应用密钥
     */
    @JsonProperty("appSecret")
    public String appSecret;

    /**
     * 盐值
     */
    @JsonProperty("saltValue")
    public String saltValue;

    /**
     * 开发者应用密钥
     */
    @JsonProperty("devAppKey")
    public String devAppKey;

    /**
     * 开发者应用密钥
     */
    @JsonProperty("devAppSecret")
    public String devAppSecret;

    /**
     * 其他字段
     */
    @JsonProperty("other")
    public String other;
}
