package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

public class PointDeductionModel {
    /**
     * 积分值
     */
    @Field(value = "Bonus")
    private Integer bonus;

    /**
     * 金额值
     */
    @Field(value = "Amount")
    private BigDecimal amount;

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
}
