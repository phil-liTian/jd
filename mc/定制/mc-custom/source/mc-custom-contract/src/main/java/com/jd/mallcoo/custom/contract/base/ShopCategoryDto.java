package com.jd.mallcoo.custom.contract.base;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ShopCategoryDto {

    @ApiModelProperty(value = "分类ID")
    private long id;

    @ApiModelProperty(value = "分类名称")
    private String name;

    @ApiModelProperty(value = "分类名称")
    private List<ShopInfoDto> shopInfoList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<ShopInfoDto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoDto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }
}
