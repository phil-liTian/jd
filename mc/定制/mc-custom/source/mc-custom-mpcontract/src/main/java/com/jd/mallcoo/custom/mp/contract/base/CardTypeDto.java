package com.jd.mallcoo.custom.mp.contract.base;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 17:46
 * @Desc
 */
public class CardTypeDto {
    /**
     * 会员卡级别ID
     */
    private Integer cardTypeID;

    /**
     * 会员卡级别名称
     */
    private String cardTypeName;

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }
}
