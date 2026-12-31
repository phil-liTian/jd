package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public  class ConsumeSkuCModel {
    /**
     * 商品名称
     */
    @JsonProperty("ShopName")
    private String shopName;
    /**
     * sku编号
     */
    @JsonProperty("SkuNumber")
    private String skuNumber;
    /**
     * 商品类别
     */
    @JsonProperty("ShopType")
    private String shopType;
    /**
     * 商品单价
     */
    @JsonProperty("ShopUnitCost")
    private double shopUnitCost;
    /**
     * 数量
     */
    @JsonProperty("ShopNumber")
    private double shopNumber;
    /**
     * 总价（原价）
     */
    @JsonProperty("ShopTotalPrice")
    private double shopTotalPrice;
    /**
     * 优惠金额
     */
    @JsonProperty("DiscountsAmount")
    private double discountsAmount;
    /**
     * 应付金额
     */
    @JsonProperty("DealWithAmount")
    private double dealWithAmount;
    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getSkuNumber() {
        return skuNumber;
    }

    public void setSkuNumber(String skuNumber) {
        this.skuNumber = skuNumber;
    }

    public String getShopType() {
        return shopType;
    }

    public void setShopType(String shopType) {
        this.shopType = shopType;
    }

    public double getShopUnitCost() {
        return shopUnitCost;
    }

    public void setShopUnitCost(double shopUnitCost) {
        this.shopUnitCost = shopUnitCost;
    }

    public double getShopNumber() {
        return shopNumber;
    }

    public void setShopNumber(double shopNumber) {
        this.shopNumber = shopNumber;
    }

    public double getShopTotalPrice() {
        return shopTotalPrice;
    }

    public void setShopTotalPrice(double shopTotalPrice) {
        this.shopTotalPrice = shopTotalPrice;
    }

    public double getDiscountsAmount() {
        return discountsAmount;
    }

    public void setDiscountsAmount(double discountsAmount) {
        this.discountsAmount = discountsAmount;
    }

    public double getDealWithAmount() {
        return dealWithAmount;
    }

    public void setDealWithAmount(double dealWithAmount) {
        this.dealWithAmount = dealWithAmount;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
