package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 不同卡级金额
 * @author mallcoo
 */
public class CardLevelMoney {

    /**
     * 会员卡名称
     */
    @Field("Title")
    private String title;

    /**
     * 会员卡等级[0~10 数字越大等级越高]
     */
    @Field("CardLevel")
    private int cardLevel;

    @Field("CardID")
    private long cardID;

    @Field("Money")
    private double money;

    // Getters and Setters

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public long getCardID() {
        return cardID;
    }

    public void setCardID(long cardID) {
        this.cardID = cardID;
    }

    public double getMoney() {
        return money;
    }

    public void setMoney(double money) {
        this.money = money;
    }
}
