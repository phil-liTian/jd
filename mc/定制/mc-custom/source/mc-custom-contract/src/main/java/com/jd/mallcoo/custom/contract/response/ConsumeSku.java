package com.jd.mallcoo.custom.contract.response;

public class ConsumeSku {
   private String shopName ;// x.ShopName,
   private String skuNumber ;// x.SkuNumber,
   private String shopType ;// x.ShopType,
   private Double shopNumber ;// x.ShopNumber,
   private Double shopTotalPrice ;// x.ShopTotalPrice,
   private Double shopUnitCost ;// x.ShopUnitCost,
   private Double dealWithAmount ;// x.DealWithAmount,
   private Double discountsAmount ;// x.DiscountsAmount,
   private String remark ;// x.Remark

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


    public Double getShopUnitCost() {
        return shopUnitCost;
    }

    public void setShopUnitCost(Double shopUnitCost) {
        this.shopUnitCost = shopUnitCost;
    }


    public Double getDealWithAmount() {
        return dealWithAmount;
    }

    public void setDealWithAmount(Double dealWithAmount) {
        this.dealWithAmount = dealWithAmount;
    }


    public Double getDiscountsAmount() {
        return discountsAmount;
    }

    public void setDiscountsAmount(Double discountsAmount) {
        this.discountsAmount = discountsAmount;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
