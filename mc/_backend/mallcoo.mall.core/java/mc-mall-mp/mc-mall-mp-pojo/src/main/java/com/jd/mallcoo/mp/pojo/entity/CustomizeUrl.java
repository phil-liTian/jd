package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 自定义链接
 */
@Data
public class CustomizeUrl {

    /**
     * 自定义链接类型
     */
    @JsonProperty("CustomUrlType")
    private Integer customUrlType;

    /**
     * AppID
     */
    @JsonProperty("AppID")
    private String appID;

    /**
     * 路径
     */
    @JsonProperty("Path")
    private String path;

    /**
     * 额外数据
     */
    @JsonProperty("ExtraData")
    private String extraData;

    public Integer getCustomUrlType() {
        return customUrlType;
    }

    public void setCustomUrlType(Integer customUrlType) {
        this.customUrlType = customUrlType;
    }

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getPath() {
        return path;
    }

    public void setPath(String path) {
        this.path = path;
    }

    public String getExtraData() {
        return extraData;
    }

    public void setExtraData(String extraData) {
        this.extraData = extraData;
    }
}
