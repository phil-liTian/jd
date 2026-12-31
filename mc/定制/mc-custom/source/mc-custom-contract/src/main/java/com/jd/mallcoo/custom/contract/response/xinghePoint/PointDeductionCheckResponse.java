package com.jd.mallcoo.custom.contract.response.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

public class PointDeductionCheckResponse extends PointDeductionResponse{

    /**
     * 最低抵扣金额
     */
    @ApiModelProperty(value = "最低抵扣金额")
    @JsonProperty("DeductionAmountMin")
    private double deductionAmountMin;

    /**
     * 最低使用积分
     */
    @ApiModelProperty(value = "最低使用积分")
    @JsonProperty("UseBonusMin")
    private double useBonusMin;

    /**
     * 积分抵现比率
     */
    @ApiModelProperty(value = "抵现比率")
    @JsonProperty("CashInRatio")
    private double cashInRatio;

    /// <summary>
    /// 整单抵扣比例
    /// </summary>
    @ApiModelProperty(value = "整单抵扣比例")
    @JsonProperty("OrderDeductionRatio")
    private double orderDeductionRatio;

    public double getDeductionAmountMin() {
        return deductionAmountMin;
    }

    public void setDeductionAmountMin(double deductionAmountMin) {
        this.deductionAmountMin = deductionAmountMin;
    }

    public double getUseBonusMin() {
        return useBonusMin;
    }

    public void setUseBonusMin(double useBonusMin) {
        this.useBonusMin = useBonusMin;
    }

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }


    public double getOrderDeductionRatio() {
        return orderDeductionRatio;
    }

    public void setOrderDeductionRatio(double orderDeductionRatio) {
        this.orderDeductionRatio = orderDeductionRatio;
    }
}
