package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 */
public class AnyHttpRequest {

    /**
     * 方法名
     */
    @JsonProperty("Method")
    private String method;
    /**
     * 参数
     */
    @JsonProperty("RequestObjs")
    private List<String> requestObj;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public List<String> getRequestObj() {
        return requestObj;
    }

    public void setRequestObj(List<String> requestObj) {
        this.requestObj = requestObj;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
