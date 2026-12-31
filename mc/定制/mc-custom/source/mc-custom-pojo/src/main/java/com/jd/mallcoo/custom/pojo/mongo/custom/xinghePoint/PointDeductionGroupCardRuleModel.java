package com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint;

import org.springframework.data.mongodb.core.mapping.Field;

public class PointDeductionGroupCardRuleModel {
    /// <summary>
    /// 卡等级
    /// </summary>
//    @Field(value = "CardID")
//    private long cardID;
    /// <summary>
    /// 卡名称
    /// </summary>
    @Field(value = "CardTitle")
    private String cardTitle;

    @Field(value = "CardLevel")
    private Integer cardLevel;

    /// <summary>
    /// 抵现比例
    /// </summary>
    @Field(value = "CashInRatio")
    private double cashInRatio;

//    public long getCardID() {
//        return cardID;
//    }
//
//    public void setCardID(long cardID) {
//        this.cardID = cardID;
//    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }
}
