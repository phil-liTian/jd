package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopListRequest extends BasePageRequest {

    @ApiModelProperty(value = "商户名称")
    private String name;

    @ApiModelProperty(value = "商户类型：1:精选商户标签; 2:新店标签; 3:新店推荐标签;")
    private Integer type;

    @ApiModelProperty(value = "拼音首字母")
    private String initial;

    @ApiModelProperty(value = "一级业态ID")
    private Integer commercialTypeID;

    @ApiModelProperty(value = "二级业态ID")
    private Integer subCommercialTypeID;

    @ApiModelProperty(value = "楼层ID")
    private Integer floorID;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getInitial() {
        return initial;
    }

    public void setInitial(String initial) {
        this.initial = initial;
    }

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public Integer getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(Integer subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }
}
