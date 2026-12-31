package com.jd.mallcoo.custom.mp.contract.response.hjlease;

import java.math.BigDecimal;

public class CardDepositAmountConfig {

    /**
     * 会员卡 主键
     */
    private Long cardTypeID;

    /**
     * 会员卡名称
     */
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    private Integer cardLevel;

    /**
     * 押金
     */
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
