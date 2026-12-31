package com.jd.mallcoo.custom.mp.contract.response.hjcar;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetCarConfigResponse {

    @ApiModelProperty(value = "单次购买时长（天）")
    private Integer day;

    /**
     * 头图
     */
    @ApiModelProperty(value = "头图")
    private String image;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String url;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String sysID;

    /**
     * 协议管理
     */
    @ApiModelProperty(value = "协议管理")
    private String description;

    /**
     * 购买数量上限（库存上限），为空或0时不限制
     */
    @ApiModelProperty(value = "购买数量上限（库存上限），为空或0时不限制")
    private Integer stockLimit;

    //region 套餐管理
    /**
     * 套餐列表
     */
    @ApiModelProperty(value = "套餐列表")
    private List<MenuInfoModel> menuList;
    //endregion


    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<MenuInfoModel> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<MenuInfoModel> menuList) {
        this.menuList = menuList;
    }

    public Integer getStockLimit() {
        return stockLimit;
    }

    public void setStockLimit(Integer stockLimit) {
        this.stockLimit = stockLimit;
    }
}
