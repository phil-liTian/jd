package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-15
 */
public class ImageTextInfo {
    /**
     * url
     */
    @Field(value = "Url")
    private String url;
    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;
    /**
     * 选择链接组件的ID
     */
    @Field(value = "SystemId")
    private String systemId;
    /**
     * 图片
     */
    @Field(value = "Picture")
    private String picture;
    /**
     * 组件描述
     */
    @Field(value = "SystemDesc")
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
