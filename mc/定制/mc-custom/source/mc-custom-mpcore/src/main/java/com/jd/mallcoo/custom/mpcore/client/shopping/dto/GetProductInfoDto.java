package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * 精选商品
 */
public class GetProductInfoDto {

    //region 商品信息
    //商品Id
    @ApiModelProperty(value = "商品Id")
    public Long ID;

    //商品名称
    @ApiModelProperty(value = "商品名称")
    public String Name;

    //商品编码
    @ApiModelProperty(value = "商品编码")
    public String Code;

    //商品图片
    @ApiModelProperty(value = "商品图片")
    public String Photo;

    //商品默认sku划线价
    @ApiModelProperty(value = "商品默认sku划线价")
    public Double MarketPrice;

    //商品默认SKU销售价
    @ApiModelProperty(value = "商品默认SKU销售价")
    public Double SumPrice;

    //商品默认SKU需支付金额
    @ApiModelProperty(value = "商品默认SKU需支付金额")
    public Double Price;

    //商品默认SKU需支付积分
    @ApiModelProperty(value = "商品默认SKU需支付积分")
    public Double Bonus;

    //库存数
    @ApiModelProperty(value = "库存数")
    public Integer StoreCount;

    //商户ID
    @ApiModelProperty(value = "商户ID")
    public Long ShopID;

    //商户名称
    @ApiModelProperty(value = "商户名称")
    public String ShopName;
    //endregion


    public Long getID() {
        return ID;
    }

    public void setID(Long ID) {
        this.ID = ID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }

    public String getPhoto() {
        return Photo;
    }

    public void setPhoto(String photo) {
        Photo = photo;
    }

    public Double getMarketPrice() {
        return MarketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        MarketPrice = marketPrice;
    }

    public Double getSumPrice() {
        return SumPrice;
    }

    public void setSumPrice(Double sumPrice) {
        SumPrice = sumPrice;
    }

    public Double getPrice() {
        return Price;
    }

    public void setPrice(Double price) {
        Price = price;
    }

    public Double getBonus() {
        return Bonus;
    }

    public void setBonus(Double bonus) {
        Bonus = bonus;
    }

    public Integer getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(Integer storeCount) {
        StoreCount = storeCount;
    }

    public Long getShopID() {
        return ShopID;
    }

    public void setShopID(Long shopID) {
        ShopID = shopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String shopName) {
        ShopName = shopName;
    }
}
