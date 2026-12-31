package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-06
 */
public  class GiftModel
{
    /**
     * ID
     */
    @JsonProperty("ID")
    private long id ;

    /**
     * 礼品编号
     */
    @JsonProperty("ItemNo")
    private String itemNo ;

    /**
     * 礼品名称
     */
    @JsonProperty("Name")
    private String name ;

    /**
     * 礼品分类id
     */
    @JsonProperty("GiftCategoryID")
    private long giftCategoryId;

    /**
     * 礼品分类名称
     */
    @JsonProperty("GiftCategoryName")
    private String giftCategoryName ;
    /**
     * 当前 库存数量
     */
    @JsonProperty("StockCount")
    private int stockCount ;

    /**
     * 库存来源
     */
    @JsonProperty("GiftType")
    private Integer giftType ;
    /**
     * 库存来源名称
     */
    @JsonProperty("GiftTypeName")
    private String giftTypeName ;
    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    private Integer payType ;
    /**
     * 支付方式名称
     */
    @JsonProperty("PayTypeName")
    private String payTypeName;

    /**
     * 支付金额
     */
    @JsonProperty("PayMoney")
    private double payMoney ;

    /**
     * 所需积分
     */
    @JsonProperty("Bonus")
    private double bonus ;

    /**
     * 物流方式
     */
    @JsonProperty("ExpressType")
    private Integer expressType ;

    /**
     * 物流方式名称
     */
    @JsonProperty("ExpressTypeName")
    private String expressTypeName;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status ;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    private String statusName ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getItemNo() {
        return itemNo;
    }

    public void setItemNo(String itemNo) {
        this.itemNo = itemNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getGiftCategoryId() {
        return giftCategoryId;
    }

    public void setGiftCategoryId(long giftCategoryId) {
        this.giftCategoryId = giftCategoryId;
    }

    public String getGiftCategoryName() {
        return giftCategoryName;
    }

    public void setGiftCategoryName(String giftCategoryName) {
        this.giftCategoryName = giftCategoryName;
    }

    public int getStockCount() {
        return stockCount;
    }

    public void setStockCount(int stockCount) {
        this.stockCount = stockCount;
    }

    public Integer getGiftType() {
        return giftType;
    }

    public void setGiftType(Integer giftType) {
        this.giftType = giftType;
    }

    public String getGiftTypeName() {
        return giftTypeName;
    }

    public void setGiftTypeName(String giftTypeName) {
        this.giftTypeName = giftTypeName;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public String getPayTypeName() {
        return payTypeName;
    }

    public void setPayTypeName(String payTypeName) {
        this.payTypeName = payTypeName;
    }

    public double getPayMoney() {
        return payMoney;
    }

    public void setPayMoney(double payMoney) {
        this.payMoney = payMoney;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public Integer getExpressType() {
        return expressType;
    }

    public void setExpressType(Integer expressType) {
        this.expressType = expressType;
    }

    public String getExpressTypeName() {
        return expressTypeName;
    }

    public void setExpressTypeName(String expressTypeName) {
        this.expressTypeName = expressTypeName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getStatusName() {
        return statusName;
    }

    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }
}
