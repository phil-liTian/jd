package com.jd.mallcoo.custom.pojo.mongo.custom.hj.pointsmall;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 积分商城礼品-会员等级价格模型
 * 不同卡级对应不同积分价格
 */
public class GiftGradePriceModel {

    /**
     * 会员卡 主键
     */
    @Field(value = "CardTypeID")
    private Long cardTypeID;

    /**
     * 会员卡名称
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 所需积分数（原价）
     */
    @Field(value = "OriginalPoints")
    private Long originalPoints;

    /**
     * 所需积分数（现价）
     */
    @Field(value = "CurrentPoints")
    private Long currentPoints;

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Long getOriginalPoints() {
        return originalPoints;
    }

    public void setOriginalPoints(Long originalPoints) {
        this.originalPoints = originalPoints;
    }

    public Long getCurrentPoints() {
        return currentPoints;
    }

    public void setCurrentPoints(Long currentPoints) {
        this.currentPoints = currentPoints;
    }
}