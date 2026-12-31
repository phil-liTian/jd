package com.jd.mallcoo.common.apidto.mall.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据商户ID集合获取其对应的商户基本信息 Model
 */
@ApiModel("根据商户ID集合获取其对应的商户基本信息 Model")
public class GetShopListByIDs {

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户名", required = false)
    private String Name;

    @ApiModelProperty(value = "商户Logo", required = false)
    private String Logo;

    @ApiModelProperty(value = "一级业态ID", required = false)
    private int CommercialTypeID;

    @ApiModelProperty(value = "一级业态名称", required = false)
    private String CommercialTypeName;

    public GetShopListByIDs() {
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String Logo) {
        this.Logo = Logo;
    }

    public int getCommercialTypeID() {
        return CommercialTypeID;
    }

    public void setCommercialTypeID(int CommercialTypeID) {
        this.CommercialTypeID = CommercialTypeID;
    }

    public String getCommercialTypeName() {
        return CommercialTypeName;
    }

    public void setCommercialTypeName(String CommercialTypeName) {
        this.CommercialTypeName = CommercialTypeName;
    }
}
