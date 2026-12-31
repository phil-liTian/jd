package com.jd.mallcoo.custom.core.client.custom.dto;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

/**
 * 物品租借 - 使用费配置（与 .NET 端 ServiceCharge 字段对齐）
 */
public class ServiceCharge implements Serializable {

    /**
     * 计费方式
     * 0 按次 元
     * 1 按时长 元/半小时
     */
    private Integer ServiceType;

    /**
     * 使用费金额
     */
    private BigDecimal Money;

    /**
     * 不同卡级使用费
     */
    private List<CardLevelMoney> CardLevelMoneyList = new ArrayList<>();

    public Integer getServiceType() { return ServiceType; }
    public void setServiceType(Integer serviceType) { ServiceType = serviceType; }

    public BigDecimal getMoney() { return Money; }
    public void setMoney(BigDecimal money) { Money = money; }

    public List<CardLevelMoney> getCardLevelMoneyList() { return CardLevelMoneyList; }
    public void setCardLevelMoneyList(List<CardLevelMoney> cardLevelMoneyList) { CardLevelMoneyList = cardLevelMoneyList; }
}