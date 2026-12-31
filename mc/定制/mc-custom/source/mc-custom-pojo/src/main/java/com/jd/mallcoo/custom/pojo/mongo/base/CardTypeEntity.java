package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/6/2 15:06
 * @desc : 文件描述
 */
public class CardTypeEntity {

    /**
     * 会员卡级别ID
     */
    @Field(value = "CardTypeID")
    private Integer cardTypeID;

    /**
     * 会员卡级别名称
     */
    @Field(value = "CardTypeName")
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
