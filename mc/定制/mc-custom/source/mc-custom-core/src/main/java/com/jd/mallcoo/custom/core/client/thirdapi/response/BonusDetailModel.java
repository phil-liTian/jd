package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class BonusDetailModel {

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;
    /**
     * 积分类型名称(调整原因)
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 商家名称
     */
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 消费金额
     */
    @JsonProperty("Amount")
    private double amount;

    /**
     * 商品名称
     */
    @JsonProperty("ProductName")
    private String productName;

    /**
     * 积分时间
     */
    @JsonProperty("TransactionTime")
    private String transactionTime;

    /**
     * 消费时间
     */
    @JsonProperty("ConsumeTime")
    private String consumeTime;

    /**
     * 交易号
     */
    @JsonProperty("TransactionNo")
    private String transactionNo;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Double bonus;

    /**
     * 额外字段
     */
    @JsonProperty("Other")
    private String other;
    @JsonProperty("ConsumeSku")
    private List<BonusSku> consumeSku;

    /**
     * 订单总金额=应付金额+优惠金额
     */
    @JsonProperty("TotalAmount")
    private Double totalAmount;
    /**
     * 优惠金额
     */
    @JsonProperty("PromotionAmount")
    private Double promotionAmount;
    /**
     * 积分历史记录ID
     */
    @JsonProperty("BonusHistoryID")
    private String bonusHistoryID;

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getTransactionTime() {
        return transactionTime;
    }

    public void setTransactionTime(String transactionTime) {
        this.transactionTime = transactionTime;
    }

    public String getConsumeTime() {
        return consumeTime;
    }

    public void setConsumeTime(String consumeTime) {
        this.consumeTime = consumeTime;
    }

    public String getTransactionNo() {
        return transactionNo;
    }

    public void setTransactionNo(String transactionNo) {
        this.transactionNo = transactionNo;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public List<BonusSku> getConsumeSku() {
        return consumeSku;
    }

    public void setConsumeSku(List<BonusSku> consumeSku) {
        this.consumeSku = consumeSku;
    }

    public Double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(Double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public Double getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(Double promotionAmount) {
        this.promotionAmount = promotionAmount;
    }

    public String getBonusHistoryID() {
        return bonusHistoryID;
    }

    public void setBonusHistoryID(String bonusHistoryID) {
        this.bonusHistoryID = bonusHistoryID;
    }
}
