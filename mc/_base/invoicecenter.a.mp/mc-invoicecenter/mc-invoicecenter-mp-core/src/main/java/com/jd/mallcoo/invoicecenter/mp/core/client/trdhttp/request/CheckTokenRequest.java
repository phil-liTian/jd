package com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.request;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 17:49
 * @desc : 文件描述
 */
public class CheckTokenRequest {
    private long mid;
    private String appId;
    private String appSecret;

    public long getMid() {
        return mid;
    }

    public void setMid(long mid) {
        this.mid = mid;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getAppSecret() {
        return appSecret;
    }

    public void setAppSecret(String appSecret) {
        this.appSecret = appSecret;
    }
}
