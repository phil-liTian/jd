package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-02-26
 */
public class BannerInfoDto {

    /**
     * 标题
     */
    @JsonProperty("Title")
    private String title;


    /**
     * 图片
     */
    @JsonProperty("Photo")
    private String photo;

    /**
     * 内容管理ID
     */
    @JsonProperty("SystemId")
    private String systemId;

    /**
     * 跳转地址
     */
    @JsonProperty("Url")
    private  String  url;

    /**
     * 描述
     */
    @JsonProperty("SystemDesc")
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
