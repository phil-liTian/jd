package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopListRequest extends BasePageRequest {

    @ApiModelProperty(value = "楼层ID")
    private Integer floorID;

    @ApiModelProperty(value = "关键字")
    private String key;

    @ApiModelProperty(value = "业态分类ID")
    private Integer categoryID;

    @ApiModelProperty(value = "业态主题ID")
    private Integer categoryThemeID;

    @ApiModelProperty(value = "主题名称ID")
    private Integer themeNameID;

    @ApiModelProperty(value = "排序(默认A-Z)： 1:A-Z; 2:Z-A")
    private Integer sortType;

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public Integer getCategoryThemeID() {
        return categoryThemeID;
    }

    public void setCategoryThemeID(Integer categoryThemeID) {
        this.categoryThemeID = categoryThemeID;
    }

    public Integer getThemeNameID() {
        return themeNameID;
    }

    public void setThemeNameID(Integer themeNameID) {
        this.themeNameID = themeNameID;
    }

    public Integer getSortType() {
        return sortType;
    }

    public void setSortType(Integer sortType) {
        this.sortType = sortType;
    }
}
