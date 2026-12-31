package com.jd.mallcoo.custom.mp.contract.request.jlcf;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
public class UpdateShopInfoExtRequest extends BaseMallIDRequest {

    /**
     * 商户Id
     */
    @JsonProperty("ShopID")
    private long shopId;
    /**
     * 商户Code
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 店铺自定义编号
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
