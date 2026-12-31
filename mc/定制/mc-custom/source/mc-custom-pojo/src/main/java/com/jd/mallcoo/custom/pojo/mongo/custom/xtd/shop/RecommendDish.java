package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 推荐菜内嵌对象
 */
public class RecommendDish {

    /**
     * 推荐菜名称（20字以内）
     */
    @Field(value = "DishName")
    private String dishName;

    /**
     * 缩略图URL
     */
    @Field(value = "ThumbnailUrl")
    private String thumbnailUrl;

    public String getDishName() {
        return dishName;
    }

    public void setDishName(String dishName) {
        this.dishName = dishName;
    }

    public String getThumbnailUrl() {
        return thumbnailUrl;
    }

    public void setThumbnailUrl(String thumbnailUrl) {
        this.thumbnailUrl = thumbnailUrl;
    }
}