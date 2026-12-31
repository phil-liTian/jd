package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author penghaiqing3
 * @Date 2025/1/8 10:22
 * @Desc TODO
 */
public class TglCardLevelEntity {

    /**
     * 卡级别ID
     */
    private String cardLevelId;

    /**
     * 会员卡级别名称
     */
    private String cardTypeName;

    /**
     * 会员卡级编号
     */
    private String cardTypeCode;

    /**
     * 权重
     */
    private int weight = 0;


    public String getCardLevelId() {
        return cardLevelId;
    }

    public void setCardLevelId(String cardLevelId) {
        this.cardLevelId = cardLevelId;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public String getCardTypeCode() {
        return cardTypeCode;
    }

    public void setCardTypeCode(String cardTypeCode) {
        this.cardTypeCode = cardTypeCode;
    }
}
