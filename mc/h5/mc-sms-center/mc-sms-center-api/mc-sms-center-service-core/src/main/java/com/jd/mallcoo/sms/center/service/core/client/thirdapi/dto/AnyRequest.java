package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
public class AnyRequest {
    /**
     * 方法名
     */
    @JsonProperty("Method")
    private String method;
    /**
     * 入参
     */
    @JsonProperty("Args")
    private List<String> args;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;

    public AnyRequest(String method, List<String> args, long mallId) {
        this.method = method;
        this.args = args;
        this.mallId = mallId;
    }

    public AnyRequest() {
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public List<String> getArgs() {
        return args;
    }

    public void setArgs(List<String> args) {
        this.args = args;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
