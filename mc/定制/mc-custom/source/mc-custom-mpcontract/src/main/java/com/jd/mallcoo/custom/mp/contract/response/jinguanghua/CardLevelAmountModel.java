package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class CardLevelAmountModel {
    //摘要:
    //     会员卡名称
    @ApiModelProperty(value = "Title")
    private String title;
    @ApiModelProperty(value = "CardCode")
    private String cardCode;
    @ApiModelProperty(value = "CardID")
    private long cardID;
    @ApiModelProperty(value = "CardLevel")
    private long cardLevel;
    @ApiModelProperty(value = "Amount")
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
