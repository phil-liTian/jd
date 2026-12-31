package com.jd.mallcoo.custom.mp.contract.response.huiju;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

public class AggregationItemModel implements Serializable {

    /**
     * ID 对应具体分类表中的 ID
     */
    @ApiModelProperty(value = "ID")
    private String itemId;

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

    @ApiModelProperty(value = "打开链接 系统ID")
    private String sysID;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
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
