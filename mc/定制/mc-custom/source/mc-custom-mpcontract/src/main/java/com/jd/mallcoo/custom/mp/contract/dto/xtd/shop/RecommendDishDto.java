package com.jd.mallcoo.custom.mp.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 推荐菜DTO
 */
public class RecommendDishDto {

    /**
     * 推荐菜名称（20字以内）
     */
    @JsonProperty("DishName")
    private String dishName;

    /**
     * 缩略图URL
     */
    @JsonProperty("ThumbnailUrl")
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