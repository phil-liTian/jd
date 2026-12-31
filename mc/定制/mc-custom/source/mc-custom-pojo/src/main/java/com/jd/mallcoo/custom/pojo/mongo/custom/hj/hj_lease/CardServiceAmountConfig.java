package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

public class CardServiceAmountConfig {


    /**
     * 是否允许会员 抵扣
     */
    @Field(value = "AllowMemberDeduction")
    private boolean allowMemberDeduction;

    /**
     * 会员卡 主键
     */
    @Field(value = "CardTypeID")
    private Long cardTypeID;

    /**
     * 会员卡名称
     */
    @Field(value = "Title")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 当前卡级 服务费抵扣金额
     */
    @Field(value = "Amount")
    private BigDecimal amount;

    /**
     * 当前卡级 服务费抵扣 时长
     */
    @Field(value = "TimeMinute")
    private Integer timeMinute;


    public boolean isAllowMemberDeduction() {
        return allowMemberDeduction;
    }

    public void setAllowMemberDeduction(boolean allowMemberDeduction) {
        this.allowMemberDeduction = allowMemberDeduction;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getTimeMinute() {
        return timeMinute;
    }

    public void setTimeMinute(Integer timeMinute) {
        this.timeMinute = timeMinute;
    }

}
