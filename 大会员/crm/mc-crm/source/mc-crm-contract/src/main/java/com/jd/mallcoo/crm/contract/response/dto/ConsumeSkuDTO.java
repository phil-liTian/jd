package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel(value = "消费商品信息")
public class ConsumeSkuDTO {

    @ApiModelProperty(value = "商品名称")
    public String shopName;


    @ApiModelProperty(value = "sku编号")
    public String skuNumber;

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

    @ApiModelProperty(value = "商品类别")
    public String shopType;


    @ApiModelProperty(value = "商品名称")
    public double shopUnitCost;


    @ApiModelProperty(value = "数量")
    public double shopNumber;


    @ApiModelProperty(value = " 总价（原价）")
    public double shopTotalPrice;

    @ApiModelProperty(value = "优惠金额")
    public double discountsAmount;


    @ApiModelProperty(value = "应付金额")
    public double dealWithAmount;


    @ApiModelProperty(value = "备注")
    public String remark;
}
