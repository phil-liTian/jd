package com.jd.mallcoo.custom.contract.dto.jlcf;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
public class ShopInfoExtDto {
    /**
     * 商户id
     */
    @JsonProperty("ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 商户code
     */
    @JsonProperty("ShopCode_MC")
    private  String shopCode_mc;

    public String getShopCode_mc() {
        return shopCode_mc;
    }

    public void setShopCode_mc(String shopCode_mc) {
        this.shopCode_mc = shopCode_mc;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
