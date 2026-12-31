package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-25
 */
public class BonusAmountDifferenceUpdateRequest {
    /**
     * 退货退积分记录id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "退货退积分记录id", required = true)
    private Long id;
    /**
     * 积分差价
     */
    @NotNull
    @ApiModelProperty(value = "积分差价", required = true)
    private BigDecimal bonusAmountDifference;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public BigDecimal getBonusAmountDifference() {
        return bonusAmountDifference;
    }

    public void setBonusAmountDifference(BigDecimal bonusAmountDifference) {
        this.bonusAmountDifference = bonusAmountDifference;
    }
}
