package com.jd.mallcoo.custom.contract.dto.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
public class BannerInfoDto {
    /**
     * 跳转链接
     */
    @JsonProperty(value = "Url")
    @ApiModelProperty(value = "跳转链接",name = "Url")
    private  String url;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(value = "标题",name = "Title")
    private  String title;

    /**
     * 图片
     */
    @JsonProperty(value = "Picture")
    @ApiModelProperty(value = "图片",name = "Picture")
    private  String picture;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }
}
