package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户简单信息
 */
@ApiModel("商户简单信息")
public class ShopInfo_CheckVCode {

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称", required = false)
    private String ShopName;

    /**
     * 商户Logo地址
     */
    @ApiModelProperty(value = "商户Logo地址", required = false)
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
