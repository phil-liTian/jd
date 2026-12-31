package com.jd.mallcoo.custom.contract.dto.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 不同卡级金额
 */
public class CardLevelAmountModel {
    //摘要:
    //     会员卡名称
    @ApiModelProperty(value = "会员卡名称")
    private String title;
    @ApiModelProperty(value = "卡代码")
    private String cardCode;
    @ApiModelProperty(value = "卡样ID")
    private long cardID;
    @ApiModelProperty(value = "卡等级")
    private long cardLevel;
    @ApiModelProperty(value = "售价")
    private BigDecimal amount;

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    public long getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(long cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public long getCardID() {
        return cardID;
    }

    public void setCardID(long cardID) {
        this.cardID = cardID;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
}
