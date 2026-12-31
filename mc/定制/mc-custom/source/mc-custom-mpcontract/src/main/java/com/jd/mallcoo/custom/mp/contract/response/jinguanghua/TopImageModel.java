package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

public class TopImageModel implements Serializable {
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
    @ApiModelProperty(value = "Url")
    private String url;

    @ApiModelProperty(value = "SysID")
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
