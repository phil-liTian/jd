package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 请求头信息
 */
@Data
public class Header {
    /**
     * Token
     */
    @JsonProperty("Token")
    private String token;

    /**
     * RPC ID
     */
    @JsonProperty("RpcID")
    private String rpcID;

    /**
     * Trace ID
     */
    @JsonProperty("TraceID")
    private String traceID;

    /**
     * 版本
     */
    @JsonProperty("Version")
    private String version;
}
