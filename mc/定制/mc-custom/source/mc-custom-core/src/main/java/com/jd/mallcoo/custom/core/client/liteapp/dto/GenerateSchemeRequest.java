package com.jd.mallcoo.custom.core.client.liteapp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 获取微信短码链接
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class GenerateSchemeRequest {
    /**
     * appId
     */
    private String appId;
    /**
     * mallId
     */
    private long mallId;
    /**
     * 是否过期
     */
    private boolean isExpire;

    /**
     * 短码目标页
     */
    private String url;
    /**
     * 过期时间
     */
    private LocalDateTime expireTime;

    @JsonProperty("AppId")
    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }
    @JsonProperty("MallId")
    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
    @JsonProperty("IsExpire")
    public boolean isExpire() {
        return isExpire;
    }

    public void setExpire(boolean expire) {
        isExpire = expire;
    }
    @JsonProperty("Url")
    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
    @JsonProperty("ExpireTime")
    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }
}
