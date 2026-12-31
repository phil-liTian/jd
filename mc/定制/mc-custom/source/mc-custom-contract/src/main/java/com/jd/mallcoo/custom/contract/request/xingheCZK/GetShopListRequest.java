package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopListRequest extends BaseMallIDRequest {


    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    @ApiModelProperty(value = "楼层ID")
    private Integer floorID;

    @ApiModelProperty(value = "关键字")
    private String key;

    @ApiModelProperty(value = "业态分类ID")
    private Integer categoryID;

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


}
