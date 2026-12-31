package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 实体
 */
@ApiModel("根据券模板ID获取其对应商户以及业态基本信息 实体")
public class GetShopByCVRID_Out {

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户名", required = false)
    private String ShopName;

    @ApiModelProperty(value = "商户Logo", required = false)
    private String Logo;

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String shopName) {
        ShopName = shopName;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String logo) {
        Logo = logo;
    }
}
