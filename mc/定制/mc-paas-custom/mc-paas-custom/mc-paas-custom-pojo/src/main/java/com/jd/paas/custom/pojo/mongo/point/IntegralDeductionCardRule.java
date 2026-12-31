package com.jd.paas.custom.pojo.mongo.point;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 卡级规则信息
 */
public class IntegralDeductionCardRule {
    /// <summary>
    /// 卡等级
    /// </summary>
    @Field(value = "CardID")
    private long cardID;
    /// <summary>
    /// 卡名称
    /// </summary>
    @Field(value = "CardTitle")
    private String cardTitle;

    @Field(value = "CardLevel")
    private Integer cardLevel;

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    /// <summary>
    /// 抵现比例
    /// </summary>
    @Field(value = "CashInRatio")
    private double cashInRatio;
    /// <summary>
    /// 抵现笔数限制
    /// </summary>
    @Field(value = "CashNumberLimit")
    private int cashNumberLimit;
    /// <summary>
    /// 单店笔数限制
    /// </summary>
    @Field(value = "SingleShopNumberLimit")
    private int singleShopNumberLimit;
    /// <summary>
    /// 单店最大抵现金额限制
    /// </summary>
    @Field(value = "CreditLimit")
    private double creditLimit;
    /// <summary>
    /// 单店金额限制
    /// </summary>
    @Field(value = "SingleShopCreditLimit")
    private double singleShopCreditLimit;
    /// <summary>
    /// 单笔最低抵扣金额
    /// </summary>
    @Field(value = "SingleMinDeductionAmount")
    private double singleMinDeductionAmount;
    /// <summary>
    /// 单笔最高抵扣金额
    /// </summary>
    @Field(value = "SingleMaxDeductionAmount")
    private double singleMaxDeductionAmount;

    @Field(value = "HasSelect")
    private boolean hasSelect;

    public long getCardID() {
        return cardID;
    }

    public void setCardID(long cardID) {
        this.cardID = cardID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }

    public int getCashNumberLimit() {
        return cashNumberLimit;
    }

    public void setCashNumberLimit(int cashNumberLimit) {
        this.cashNumberLimit = cashNumberLimit;
    }

    public int getSingleShopNumberLimit() {
        return singleShopNumberLimit;
    }

    public void setSingleShopNumberLimit(int singleShopNumberLimit) {
        this.singleShopNumberLimit = singleShopNumberLimit;
    }

    public double getCreditLimit() {
        return creditLimit;
    }

    public void setCreditLimit(double creditLimit) {
        this.creditLimit = creditLimit;
    }

    public double getSingleShopCreditLimit() {
        return singleShopCreditLimit;
    }

    public void setSingleShopCreditLimit(double singleShopCreditLimit) {
        this.singleShopCreditLimit = singleShopCreditLimit;
    }

    public double getSingleMinDeductionAmount() {
        return singleMinDeductionAmount;
    }

    public void setSingleMinDeductionAmount(double singleMinDeductionAmount) {
        this.singleMinDeductionAmount = singleMinDeductionAmount;
    }

    public double getSingleMaxDeductionAmount() {
        return singleMaxDeductionAmount;
    }

    public void setSingleMaxDeductionAmount(double singleMaxDeductionAmount) {
        this.singleMaxDeductionAmount = singleMaxDeductionAmount;
    }

    public boolean isHasSelect() {
        return hasSelect;
    }

    public void setHasSelect(boolean hasSelect) {
        this.hasSelect = hasSelect;
    }
}
