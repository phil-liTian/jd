package com.jd.mallcoo.custom.core.client.thirdapi.response;

public class BonusSku {
    /**
     * 商品名称
     */
    private String shopName;

    /**
     * sku编号
     */
    private String skuNumber;

    /**
     * 商品类别
     */
    private String shopType;

    /**
     * 商品单价
     */
    private Double shopUnitCost;

    /**
     * 数量
     */
    private Double shopNumber;

    /**
     * 总价（原价）
     */
    private Double shopTotalPrice;

    /**
     * 优惠金额
     */
    private Double discountsAmount;

    /**
     * 应付金额
     */
    private Double dealWithAmount;

    /**
     * 备注
     */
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

    public Double getShopUnitCost() {
        return shopUnitCost;
    }

    public void setShopUnitCost(Double shopUnitCost) {
        this.shopUnitCost = shopUnitCost;
    }

    public Double getShopNumber() {
        return shopNumber;
    }

    public void setShopNumber(Double shopNumber) {
        this.shopNumber = shopNumber;
    }

    public Double getShopTotalPrice() {
        return shopTotalPrice;
    }

    public void setShopTotalPrice(Double shopTotalPrice) {
        this.shopTotalPrice = shopTotalPrice;
    }

    public Double getDiscountsAmount() {
        return discountsAmount;
    }

    public void setDiscountsAmount(Double discountsAmount) {
        this.discountsAmount = discountsAmount;
    }

    public Double getDealWithAmount() {
        return dealWithAmount;
    }

    public void setDealWithAmount(Double dealWithAmount) {
        this.dealWithAmount = dealWithAmount;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
