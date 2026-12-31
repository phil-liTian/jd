package com.jd.mallcoo.crm.client.vo;

import java.time.LocalDateTime;

public class GetUpgradeRulesDTO{
    /**
     * 权重
     */
    private int weight;

    /**
     * 目标卡等级ID
     */
    private Long cardTypeAfterId;
    /**
     * 升级备注
     */
    private String remark;

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
