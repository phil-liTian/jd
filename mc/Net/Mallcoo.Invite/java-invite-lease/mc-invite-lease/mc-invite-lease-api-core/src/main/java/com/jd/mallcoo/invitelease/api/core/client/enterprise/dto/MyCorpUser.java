package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 我的企微用户模型
 * 对应 C# MyCorpUser
 */
public class MyCorpUser {
    
    /**
     * 名称
     */
    @JsonProperty("name")
    private String name;
    
    /**
     * 企微用户ID
     */
    @JsonProperty("qywxUserId")
    private String qywxUserId;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getQywxUserId() {
        return qywxUserId;
    }

    public void setQywxUserId(String qywxUserId) {
        this.qywxUserId = qywxUserId;
    }
}