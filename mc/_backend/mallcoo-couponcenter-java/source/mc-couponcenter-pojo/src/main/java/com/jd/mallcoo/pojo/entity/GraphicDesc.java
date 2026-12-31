package com.jd.mallcoo.pojo.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 图文介绍
 */
public class GraphicDesc {

    /**
     * 图片
     */
    @Field("ImgUrl")
    private String imgUrl;

    /**
     * 介绍
     */
    @Field("Desc")
    private String desc;

    // Getters and Setters

    public String getImgUrl() {
        return imgUrl;
    }

    public void setImgUrl(String imgUrl) {
        this.imgUrl = imgUrl;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
