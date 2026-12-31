package com.jd.mallcoo.open.contract.mpapi;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class GetApiReactionLogListPageRequest extends BasePageRequest {

    /**
     * 类型  0-回调 1-通知
     */
    private int type;

    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime requestStartTime;

    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime requestEndTime;

    private String appId;

    private String publicKey;

    private String sign;

    private String traceId;

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public LocalDateTime getRequestStartTime() {
        return requestStartTime;
    }

    public void setRequestStartTime(LocalDateTime requestStartTime) {
        this.requestStartTime = requestStartTime;
    }

    public LocalDateTime getRequestEndTime() {
        return requestEndTime;
    }

    public void setRequestEndTime(LocalDateTime requestEndTime) {
        this.requestEndTime = requestEndTime;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getTraceId() {
        return traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }
}
