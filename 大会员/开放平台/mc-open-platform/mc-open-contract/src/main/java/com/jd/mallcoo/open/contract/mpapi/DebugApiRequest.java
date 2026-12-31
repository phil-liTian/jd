package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

/**
 * 接口调试入参
 */
public class DebugApiRequest {

    @NotNull(message = "接口完整地址不能为空")
    private String apiUrl;

    @NotNull(message = "公钥为空")
    private String publicKey;

    private String method;

    @NotNull(message = "私钥不能为空")
    private String privateKey;

    @NotNull(message = "AppID不能为空")
    private String appID;

    @NotNull(message = "当前时间不能为空")
    private String timeStamp;

    @NotNull(message = "请求参数不能为空")
    private String requestJsonStr;

    public String getApiUrl() {
        return apiUrl;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(String timeStamp) {
        this.timeStamp = timeStamp;
    }

    public String getRequestJsonStr() {
        return requestJsonStr;
    }

    public void setRequestJsonStr(String requestJsonStr) {
        this.requestJsonStr = requestJsonStr;
    }
}
