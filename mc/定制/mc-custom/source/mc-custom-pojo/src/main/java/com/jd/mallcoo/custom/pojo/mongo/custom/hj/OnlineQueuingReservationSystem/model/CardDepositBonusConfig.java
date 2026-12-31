package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 荟聚 儿童乐园排号
 * 会员卡 卡级 支付积分配置
 */
public class CardDepositBonusConfig {

    /**
     * 会员卡 主键
     */
    @Field(value = "id")
    private Long id;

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
     * 需支付积分
     */
    @Field(value = "Bonus")
    private Integer bonus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }
}
