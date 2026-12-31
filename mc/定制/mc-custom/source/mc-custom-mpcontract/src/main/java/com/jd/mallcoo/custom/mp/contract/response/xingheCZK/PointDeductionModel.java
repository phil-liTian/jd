package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class PointDeductionModel {

    @ApiModelProperty(value = "积分值")
    private Integer bonus;

    @ApiModelProperty(value = "金额值")
    private BigDecimal amount;

    @ApiModelProperty(value = "最大金额值")
    private BigDecimal maxAmount;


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

    public BigDecimal getMaxAmount() {
        return maxAmount;
    }

    public void setMaxAmount(BigDecimal maxAmount) {
        this.maxAmount = maxAmount;
    }
}
