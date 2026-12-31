package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class ApiReactionLogListDTO {

    /**
     * 应用ID
     */
    private String appId;

    /**
     * 公钥
     */
    private String publicKey;

    /**
     * 签名字符串
     */
    private String sign;

    /**
     * 追踪ID【请求进入时生成的日志ID】
     */
    private String traceId;

    /**
     * 请求内容
     */
    private String cipherJson;

    /**
     * 业务系统发给第三方的json请求数据(未加密)
     */
    private String requestJson;

    /**
     * 返回内容
     */
    private String responseJson;

    /**
     * 异常描述
     */
    private String exceptionDesc;

    /**
     * 请求时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SS", timezone = "GMT+8")
    private LocalDateTime requestTime;

    /**
     * 状态 0-失败 1-成功
     */
    private int status;

    /**
     * 第三方url
     */
    private String url;

    /**
     * 开放平台接口url
     */
    private String openUrl;

    /**
     * 源系统身份标识
     */
    private String sourceSystem;

    /**
     * 通知code
     */
    private String notifyCode;

    public String getRequestJson() {
        return requestJson;
    }

    public void setRequestJson(String requestJson) {
        this.requestJson = requestJson;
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

    public String getResponseJson() {
        return this.responseJson;
    }

    public void setResponseJson(String responseJson) {
        this.responseJson = responseJson;
    }

    public LocalDateTime getRequestTime() {
        return this.requestTime;
    }

    public void setRequestTime(LocalDateTime requestTime) {
        this.requestTime = requestTime;
    }

    public String getCipherJson() {
        return this.cipherJson;
    }

    public void setCipherJson(String cipherJson) {
        this.cipherJson = cipherJson;
    }

    public String getExceptionDesc() {
        return this.exceptionDesc;
    }

    public void setExceptionDesc(String exceptionDesc) {
        this.exceptionDesc = exceptionDesc;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getUrl() {
        return this.url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getOpenUrl() {
        return this.openUrl;
    }

    public void setOpenUrl(String openUrl) {
        this.openUrl = openUrl;
    }

    public String getSourceSystem() {
        return this.sourceSystem;
    }

    public void setSourceSystem(String sourceSystem) {
        this.sourceSystem = sourceSystem;
    }

    public String getNotifyCode() {
        return this.notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }
}
