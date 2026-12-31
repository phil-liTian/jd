package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2026-02-26
 */
public class BannerInfo {

    /**
     * 标题
     */
    @Field("Title")
    private String title;


    /**
     * 图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 内容管理ID
     */
    @Field("SystemId")
    private String systemId;

    /**
     * 跳转地址
     */
    @Field("Url")
    private  String  url;

    /**
     * 描述
     */
    @Field("SystemDesc")
    private  String systemDesc;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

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
}
