package com.jd.mallcoo.crm.contract.request.consume;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class ConsumeSkuCModel {

    /**
     * 商品名称
     */
    @ApiModelProperty(value = "商品名称")
    private String goodsName;


    /**
     * sku编号
     */
    @ApiModelProperty(value = "sku编号")
    private String skuNumber;


    /**
     * 商品类别
     */
    @ApiModelProperty(value = "商品类别")
    private String goodsType;


    /**
     * 商品单价
     */
    @ApiModelProperty(value = "商品单价")
    private BigDecimal goodsUnitCost;


    /**
     * 数量
     */
    @ApiModelProperty(value = "数量")
    private BigDecimal goodsNumber;


    /**
     * 总价（原价）
     */
    @ApiModelProperty(value = "总价（原价）")
    public BigDecimal goodsTotalPrice;

    /**
     * 优惠金额
     */
    @ApiModelProperty(value = "优惠金额")
    public BigDecimal discountsAmount;


    /**
     * 应付金额
     */
    @ApiModelProperty(value = "应付金额")
    public BigDecimal dealWithAmount;

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String shopName) {
        this.goodsName = shopName;
    }

    public String getSkuNumber() {
        return skuNumber;
    }

    public void setSkuNumber(String skuNumber) {
        this.skuNumber = skuNumber;
    }

    public String getGoodsType() {
        return goodsType;
    }

    public void setGoodsType(String shopType) {
        this.goodsType = shopType;
    }

    public BigDecimal getGoodsUnitCost() {
        return goodsUnitCost;
    }

    public void setGoodsUnitCost(BigDecimal shopUnitCost) {
        this.goodsUnitCost = shopUnitCost;
    }

    public BigDecimal getGoodsNumber() {
        return goodsNumber;
    }

    public void setGoodsNumber(BigDecimal shopNumber) {
        this.goodsNumber = shopNumber;
    }

    public BigDecimal getGoodsTotalPrice() {
        return goodsTotalPrice;
    }

    public void setGoodsTotalPrice(BigDecimal shopTotalPrice) {
        this.goodsTotalPrice = shopTotalPrice;
    }

    public BigDecimal getDiscountsAmount() {
        return discountsAmount;
    }

    public void setDiscountsAmount(BigDecimal discountsAmount) {
        this.discountsAmount = discountsAmount;
    }

    public BigDecimal getDealWithAmount() {
        return dealWithAmount;
    }

    public void setDealWithAmount(BigDecimal dealWithAmount) {
        this.dealWithAmount = dealWithAmount;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    /**
     * 备注
     */
    public String remark;
}
