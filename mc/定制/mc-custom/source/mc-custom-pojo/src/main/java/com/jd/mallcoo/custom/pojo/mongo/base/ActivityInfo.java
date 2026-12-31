package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 活动信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 活动信息
 */
public class ActivityInfo {
    /**
     * 商户ID
     */
    @Field(value = "Id")
    private long id;
    /**
     * 商户名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 商品SKU图片
     */
    @Field(value = "Photo")
    private String photo;

    public ActivityInfo(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public ActivityInfo() {
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }
}
