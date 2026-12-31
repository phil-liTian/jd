package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.NotBlank;
import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class CheckOpenAuthRequest {

    /**
     * 接口名称（包含版本号）
     */
    @NotBlank
    private String apiName;

    /**
     * AppID
     */
    @NotBlank
    private String appId;

    /**
     * 项目ID
     */
    private String mallId;

    /**
     * publicKey
     */
    @NotBlank
    private String publicKey;

    /**
     * TimeStamp
     */
    @NotBlank
    private String timeStamp;

    /**
     * Sign
     */
    @NotBlank
    private String sign;

    /**
     * JsonData
     */
    @NotBlank
    private String jsonData;

    /**
     * 请求时间
     */
    private LocalDateTime requestTime;

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getMallId() {
        return mallId;
    }

    public void setMallId(String mallId) {
        this.mallId = mallId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(String timeStamp) {
        this.timeStamp = timeStamp;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getJsonData() {
        return jsonData;
    }

    public void setJsonData(String jsonData) {
        this.jsonData = jsonData;
    }

    public LocalDateTime getRequestTime() {
        return this.requestTime;
    }

    public void setRequestTime(LocalDateTime requestTime) {
        this.requestTime = requestTime;
    }
}
