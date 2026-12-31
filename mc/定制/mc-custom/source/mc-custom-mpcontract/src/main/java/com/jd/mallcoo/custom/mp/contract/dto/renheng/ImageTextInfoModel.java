package com.jd.mallcoo.custom.mp.contract.dto.renheng;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class ImageTextInfoModel {
    /**
     * url
     */
    @ApiModelProperty(name = "url",value = "url")
    private String url;
    /**
     * 标题
     */
    @ApiModelProperty(name = "title",value = "标题")
    private String title;
    /**
     * 选择链接组件的ID
     */
    @ApiModelProperty(name = "systemId",value = "选择链接组件的ID")
    private String systemId;
    /**
     * 图片
     */
    @ApiModelProperty(name = "picture",value = "图片")
    private String picture;
    /**
     * 组件描述
     */
    @ApiModelProperty(name = "systemDesc",value = "图片")
    private String systemDesc;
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

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }
}
