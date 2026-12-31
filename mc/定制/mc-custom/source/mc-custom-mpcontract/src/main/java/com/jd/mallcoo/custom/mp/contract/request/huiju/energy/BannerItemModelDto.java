package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import io.swagger.annotations.ApiModelProperty;

public class BannerItemModelDto {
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

    @ApiModelProperty(value = "组件描述")
    private String sysDesc;

    public String getSysDesc() {
        return sysDesc;
    }

    public void setSysDesc(String sysDesc) {
        this.sysDesc = sysDesc;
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

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }
}
