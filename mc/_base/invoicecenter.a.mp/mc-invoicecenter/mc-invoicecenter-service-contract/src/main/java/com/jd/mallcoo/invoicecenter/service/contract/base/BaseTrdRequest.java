package com.jd.mallcoo.invoicecenter.service.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:34
 * @desc : 文件描述
 */
public class BaseTrdRequest {
    /**
     * mid
     */
    @JsonProperty("mid")
    public long mid;

    /**
     * appId
     */
    @JsonProperty("appId")
    public String appId;

    /**
     * appSecret
     */
    @JsonProperty("appSecret")
    public String appSecret;

    /**
     * 盐值
     */
    @JsonProperty("saltValue")
    public String saltValue;

    /**
     * 开发者AppKey
     */
    @JsonProperty("devAppKey")
    public String devAppKey;

    /**
     * 开发者AppSecret
     */
    @JsonProperty("devAppSecret")
    public String devAppSecret;

    /**
     * 预留字段
     */
    @JsonProperty("other")
    public String other;
}
