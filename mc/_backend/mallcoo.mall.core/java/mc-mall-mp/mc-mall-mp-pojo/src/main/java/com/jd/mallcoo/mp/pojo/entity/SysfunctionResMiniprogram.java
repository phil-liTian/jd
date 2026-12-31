package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 小程序配置
 */
@Data
public class SysfunctionResMiniprogram {

    /**
     * 小程序AppID
     */
    @JsonProperty("AppID")
    private String appID;

    /**
     * 页面路径
     */
    @JsonProperty("Path")
    private String path;

    /**
     * 额外数据
     */
    @JsonProperty("ExtraData")
    private String extraData;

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
