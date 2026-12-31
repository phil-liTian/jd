package com.jd.mallcoo.custom.core.client.liteapp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 商场小程序列表
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class AcquireWxMiniAppDto {
    /**
     * 商场名称
     */
   private String name;
    /**
     * appId
     */
   private String appId;
    /**
     * 当前线上版本号
     */
   private String Version;
    /**
     * 是否开启模板消息跳转小程序
     */
   private Boolean IsCanJump;
    /**
     * 小程序发布相关中小程序管理中ID
     */
   private Long miniId;
    /**
     * 小程序类型
     */
   private Long liteAppType;

    public String getName() {
        return name;
    }
    @JsonProperty("Name")
    public void setName(String name) {
        this.name = name;
    }

    public String getAppId() {
        return appId;
    }
    @JsonProperty("AppID")
    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getVersion() {
        return Version;
    }
    @JsonProperty("Version")
    public void setVersion(String version) {
        Version = version;
    }

    public Boolean getCanJump() {
        return IsCanJump;
    }
    @JsonProperty("IsCanJump")
    public void setCanJump(Boolean canJump) {
        IsCanJump = canJump;
    }

    public Long getMiniId() {
        return miniId;
    }
    @JsonProperty("MiniId")
    public void setMiniId(Long miniId) {
        this.miniId = miniId;
    }

    public Long getLiteAppType() {
        return liteAppType;
    }
    @JsonProperty("LiteAppType")
    public void setLiteAppType(Long liteAppType) {
        this.liteAppType = liteAppType;
    }
}
