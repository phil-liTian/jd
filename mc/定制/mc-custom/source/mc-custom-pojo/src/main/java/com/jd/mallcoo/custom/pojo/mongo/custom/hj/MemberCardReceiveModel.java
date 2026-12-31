package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 会员领取
 */
public class MemberCardReceiveModel implements Serializable {
    public MemberCardReceiveModel() {
    }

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
     * 第三方卡关联代码
     */
    @Field(value = "Code")
    private String code;
    /**
     * 卡样图片
     */
    @Field(value = "Photo")
    private String photo;

    /**
     * 元
     */
    @Field(value = "Amount")
    private Double amount;

    /**
     * 积分
     */
    @Field(value = "Bonus")
    private Double bonus;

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

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
