package com.jd.mallcoo.custom.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 推荐菜DTO（C端）
 */
@ApiModel("推荐菜")
public class RecommendDishDto {

    @ApiModelProperty("推荐菜名称")
    @JsonProperty("DishName")
    private String dishName;

    @ApiModelProperty("缩略图URL")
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