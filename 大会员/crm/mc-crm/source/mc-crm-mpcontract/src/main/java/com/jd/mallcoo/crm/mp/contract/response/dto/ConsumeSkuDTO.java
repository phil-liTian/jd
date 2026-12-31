package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ConsumeSkuDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long projectId;

    /**
     * 商品名称
     */
    @ApiModelProperty("商品名称")
    private String goodsName;

    /**
     * sku编号
     */
    @ApiModelProperty("sku编号")
    private String skuNumber;

    /**
     * 商品类别
     */
    @ApiModelProperty("商品类别")
    private String goodsType;

    /**
     * 商品单价
     */
    @ApiModelProperty("商品单价")
    private BigDecimal goodsUnitCost;

    /**
     * 数量
     */
    @ApiModelProperty("数量")
    private BigDecimal goodsNumber;

//    /**
//     * 单位
//     */
//    private String goodsUnit;

    /**
     * 总价（原价）
     */
    @ApiModelProperty("总价（原价）")
    private BigDecimal goodsTotalPrice;

    /**
     * 优惠金额
     */
    @ApiModelProperty("优惠金额")
    private BigDecimal discountsAmount;

    /**
     * 应付金额
     */
    @ApiModelProperty("应付金额")
    private BigDecimal dealWithAmount;

    /**
     * 内部交易编号
     */
    @ApiModelProperty("内部交易编号")
    private String tradeId;

    /**
     * 备注
     */
    @ApiModelProperty("备注")
    private String bizRemark;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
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

    public void setGoodsType(String goodsType) {
        this.goodsType = goodsType;
    }

    public BigDecimal getGoodsUnitCost() {
        return goodsUnitCost;
    }

    public void setGoodsUnitCost(BigDecimal goodsUnitCost) {
        this.goodsUnitCost = goodsUnitCost;
    }

    public BigDecimal getGoodsNumber() {
        return goodsNumber;
    }

    public void setGoodsNumber(BigDecimal goodsNumber) {
        this.goodsNumber = goodsNumber;
    }

//    public String getGoodsUnit() {
//        return goodsUnit;
//    }

//    public void setGoodsUnit(String goodsUnit) {
//        this.goodsUnit = goodsUnit;
//    }

    public BigDecimal getGoodsTotalPrice() {
        return goodsTotalPrice;
    }

    public void setGoodsTotalPrice(BigDecimal goodsTotalPrice) {
        this.goodsTotalPrice = goodsTotalPrice;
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

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getBizRemark() {
        return bizRemark;
    }

    public void setBizRemark(String bizRemark) {
        this.bizRemark = bizRemark;
    }
}
