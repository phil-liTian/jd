package com.jd.mallcoo.custom.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-10
 */
public class GetShopInfoByIDModel {

    /**
     * 商场
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 商场名称
     */

    @JsonProperty("MallName")
    private String mallName ;
    /**
     * 商户ID
     */

    @JsonProperty("ShopID")
    private long shopId ;
    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    private String shopName ;
    /**
     * 自定义编号
     */
    @JsonProperty("ShopCode")
    private String shopCode ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
