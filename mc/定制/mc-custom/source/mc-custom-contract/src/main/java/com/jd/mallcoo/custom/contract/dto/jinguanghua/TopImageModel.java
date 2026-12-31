package com.jd.mallcoo.custom.contract.dto.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

public class TopImageModel implements Serializable {
    public TopImageModel() {
    }

    /**
     * 标题
     */
    @ApiModelProperty(value = "标题")
    private String title;

    /**
     * 图片
     */
    @ApiModelProperty(value = "图片")
    private String image;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String url;

    @ApiModelProperty(value = "打开 链接")
    private String sysID;

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
