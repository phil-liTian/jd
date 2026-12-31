package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 基础请求模型
 */
public class BaseRequest {

    /**
     * 请求时间戳
     */
    @JsonProperty("Timestamp")
    private Long timestamp;

    /**
     * 请求签名
     */
    @JsonProperty("Sign")
    private String sign;

    /**
     * 扩展参数
     */
    @JsonProperty("ExtParams")
    private String extParams;

    public Long getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(Long timestamp) {
        this.timestamp = timestamp;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getExtParams() {
        return extParams;
    }

    public void setExtParams(String extParams) {
        this.extParams = extParams;
    }
}
