package com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */

public class BannerDto {
    /**
     * 图片
     */
    @ApiModelProperty(value = "图片",name = "Image")
    @JsonProperty("Image")
    private String image;
    /**
     * 链接
     */
    @JsonProperty("LinkUrl")
    @ApiModelProperty(value = "链接",name = "LinkUrl")
    private String linkUrl;

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(String linkUrl) {
        this.linkUrl = linkUrl;
    }
}
