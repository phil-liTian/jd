package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ImageTextInfoDto {
    /**
     * url
     */
    @JsonProperty(value = "Url")
    private String url;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    private String title;
    /**
     * 选择链接组件的ID
     */
    @JsonProperty(value = "SystemId")
    private String systemId;
    /**
     * 图片
     */
    @JsonProperty(value = "Picture")
    private String picture;
    /**
     * 组件描述
     */
    @JsonProperty(value = "SystemDesc")
    private String systemDesc;

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }
}
