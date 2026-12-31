package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

public class CardDepositAmountConfig {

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
     * 押金
     */
    @Field(value = "Amount")
    private BigDecimal amount;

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
}
