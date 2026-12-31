package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 商户信息
 */
public class ShopInfo {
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

    public ShopInfo(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public ShopInfo() {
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
}
