package com.jd.mallcoo.custom.core.client.jd.dto;

/**
 * 京东Plus应用配置
 * 从MallExtentionConfig读取，配置Key: JD_PLUS_APP
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
public class JdPlusAppConfig {

    /**
     * 应用AppKey
     */
    private String appKey;

    /**
     * 应用AppSecret
     */
    private String appSecret;

    /**
     * 系统ID
     */
    private String systemId;

    public String getAppKey() {
        return appKey;
    }

    public void setAppKey(String appKey) {
        this.appKey = appKey;
    }

    public String getAppSecret() {
        return appSecret;
    }

    public void setAppSecret(String appSecret) {
        this.appSecret = appSecret;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }
}
