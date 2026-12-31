package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class PointDeductionModelDto {

    @ApiModelProperty(value = "积分值")
    private Integer bonus;

    @ApiModelProperty(value = "金额值")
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
