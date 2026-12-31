package com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

public class MemberLevelBenefit {
    /**
     * 商场卡级信息
     */
    @Field("CardTypeID")
    private Integer cardTypeID;
    @Field("CardLevel")
    private Integer cardLevel;
    @Field("CardTitle")
    private String cardTitle;

    @Field("DailyQuota")
    private Integer dailyQuota;          // 每日可用份数

    @Field("DiscountAmount")
    private BigDecimal discountAmount;   // 每份优惠金额

    @Field("IsEnabled")
    private Boolean isEnabled;           // 是否启用

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getDailyQuota() {
        return dailyQuota;
    }

    public void setDailyQuota(Integer dailyQuota) {
        this.dailyQuota = dailyQuota;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public Boolean getEnabled() {
        return isEnabled;
    }

    public void setEnabled(Boolean enabled) {
        isEnabled = enabled;
    }
}
