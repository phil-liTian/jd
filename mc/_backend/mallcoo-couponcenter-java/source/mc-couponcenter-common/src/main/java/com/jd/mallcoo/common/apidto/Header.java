package com.jd.mallcoo.common.apidto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2022-05-31
 */
public class Header {
    @JsonProperty("token")
    private String token;

    @JsonProperty("rpcID")
    private String rpcId;

    @JsonProperty("traceID")
    private String TraceId;

    @JsonProperty("version")
    private String version;

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public String getRpcId() {
        return rpcId;
    }

    public void setRpcId(String rpcId) {
        this.rpcId = rpcId;
    }

    public String getTraceId() {
        return TraceId;
    }

    public void setTraceId(String traceId) {
        TraceId = traceId;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }
}
