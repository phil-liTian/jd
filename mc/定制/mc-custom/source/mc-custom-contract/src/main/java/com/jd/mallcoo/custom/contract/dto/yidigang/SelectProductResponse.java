package com.jd.mallcoo.custom.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

/**
 * 精选商品
 */
public class SelectProductResponse {

    //region 商品信息
    //商品Id
    @ApiModelProperty(value = "商品Id")
    private Long productID;

    //商品名称
    @ApiModelProperty(value = "商品名称")
    private String productName;

    //商品编码
    @ApiModelProperty(value = "商品编码")
    private String productCode;

    //商品图片
    @ApiModelProperty(value = "商品图片")
    private String productPhoto;

    //商品默认sku划线价
    @ApiModelProperty(value = "商品默认sku划线价")
    private Double MarketPrice;

    //商品默认SKU销售价
    @ApiModelProperty(value = "商品默认SKU销售价")
    private Double SumPrice;

    //商品默认SKU需支付金额
    @ApiModelProperty(value = "商品默认SKU需支付金额")
    private Double Price;

    //商品默认SKU需支付积分
    @ApiModelProperty(value = "商品默认SKU需支付积分")
    private Double Bonus;

    public Long getProductID() {
        return productID;
    }

    public void setProductID(Long productID) {
        this.productID = productID;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    public String getProductPhoto() {
        return productPhoto;
    }

    public void setProductPhoto(String productPhoto) {
        this.productPhoto = productPhoto;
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
}
