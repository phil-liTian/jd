package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商品信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 商品信息
 */
public class ProductInfo {
    /**
     * 商品ID
     */
    @Field(value = "Id")
    private long id;
    /**
     * 商品名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 商品SKU图片
     */
    @Field(value = "Photo")
    private String photo;

    public ProductInfo(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public ProductInfo() {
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
