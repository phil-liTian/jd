package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;
import java.util.ArrayList;

/**
 * 服务费
 * @author mallcoo
 */
public class ServiceCharge {

    public ServiceCharge() {
        this.cardLevelMoneyList = new ArrayList<>();
    }

    /**
     * 0 按次 元
     * 1 按时长 元/半小时
     */
    @Field("ServiceType")
    private int serviceType;

    @Field("Money")
    private BigDecimal money;

    /**
     * 不同卡级服务费
     */
    @Field("CardLevelMoneyList")
    private List<CardLevelMoney> cardLevelMoneyList;

    // Getters and Setters

    public int getServiceType() {
        return serviceType;
    }

    public void setServiceType(int serviceType) {
        this.serviceType = serviceType;
    }

    public BigDecimal getMoney() {
        return money;
    }

    public void setMoney(BigDecimal money) {
        this.money = money;
    }

    public List<CardLevelMoney> getCardLevelMoneyList() {
        return cardLevelMoneyList;
    }

    public void setCardLevelMoneyList(List<CardLevelMoney> cardLevelMoneyList) {
        this.cardLevelMoneyList = cardLevelMoneyList;
    }
}
