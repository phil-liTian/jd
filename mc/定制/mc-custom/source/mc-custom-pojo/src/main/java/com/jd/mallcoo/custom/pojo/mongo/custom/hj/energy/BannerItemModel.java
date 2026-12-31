package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

public class BannerItemModel implements Serializable {
    public BannerItemModel() {
    }

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;

    /**
     * 图片
     */
    @Field(value = "Image")
    private String image;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    @Field(value = "SysID")
    private String sysID;

    /**
     * 组件描述
     */
    @Field(value = "SysDesc")
    private String sysDesc;

    public String getSysDesc() {
        return sysDesc;
    }

    public void setSysDesc(String sysDesc) {
        this.sysDesc = sysDesc;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
