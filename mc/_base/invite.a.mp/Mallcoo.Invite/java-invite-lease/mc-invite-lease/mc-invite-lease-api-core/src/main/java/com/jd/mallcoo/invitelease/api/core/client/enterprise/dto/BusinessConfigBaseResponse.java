package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 企微配置基础响应
 * 对应 C# BusinessConfigBaseResponse
 */
public class BusinessConfigBaseResponse {
    
    /**
     * 业务状态码
     */
    @JsonProperty("bizCode")
    private Integer bizCode;
    
    /**
     * 业务信息
     */
    @JsonProperty("msg")
    private String msg;

    public Integer getBizCode() {
        return bizCode;
    }

    public void setBizCode(Integer bizCode) {
        this.bizCode = bizCode;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}