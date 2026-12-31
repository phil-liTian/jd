package com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */
public class BannerInfo {

    @Field(value = "SystemId")
    private  String systemId;

    @Field(value = "Url")
    private  String url;

    @Field(value = "SystemDesc")
    private  String systemDesc;

    /**
     * 标题
     */
    @Field(value = "Title")
    private  String title;

    /**
     * 图片
     */
    @Field(value = "Picture")
    private  String picture;

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }
}
