package com.jd.mallcoo.custom.core.client.custom.dto;

import java.io.Serializable;

/**
 * 物品租借 - 不同卡级金额（与 .NET 端 CardLevelMoney 字段对齐）
 */
public class CardLevelMoney implements Serializable {

    /**
     * 会员卡名称
     */
    private String Title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    private Integer CardLevel;

    /**
     * 会员卡 ID
     */
    private Long CardID;

    /**
     * 金额
     */
    private Double Money;

    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }

    public Integer getCardLevel() { return CardLevel; }
    public void setCardLevel(Integer cardLevel) { CardLevel = cardLevel; }

    public Long getCardID() { return CardID; }
    public void setCardID(Long cardID) { CardID = cardID; }

    public Double getMoney() { return Money; }
    public void setMoney(Double money) { Money = money; }
}