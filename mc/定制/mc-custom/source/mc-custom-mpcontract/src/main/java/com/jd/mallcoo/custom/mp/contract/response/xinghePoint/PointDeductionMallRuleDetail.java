package com.jd.mallcoo.custom.mp.contract.response.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.PointDeductionRuleDto;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionMallRuleDetail extends PointDeductionRuleDto {

    @ApiModelProperty(value = "全局整单折扣比率")
    private double groupOrderDeductionRatio;

    /// <summary>
    /// 最低订单金额
    /// </summary>
    @ApiModelProperty(value = "最低订单金额")
    private double minOrderAmount;

    /// <summary>
    /// 最低订单金额
    /// </summary>
    @ApiModelProperty(value = "全局最低订单金额")
    private double groupMinOrderAmount;

    public double getMinOrderAmount() {
        return minOrderAmount;
    }

    public void setMinOrderAmount(double minOrderAmount) {
        this.minOrderAmount = minOrderAmount;
    }

    public double getGroupMinOrderAmount() {
        return groupMinOrderAmount;
    }

    public void setGroupMinOrderAmount(double groupMinOrderAmount) {
        this.groupMinOrderAmount = groupMinOrderAmount;
    }

    public double getGroupOrderDeductionRatio() {
        return groupOrderDeductionRatio;
    }

    public void setGroupOrderDeductionRatio(double groupOrderDeductionRatio) {
        this.groupOrderDeductionRatio = groupOrderDeductionRatio;
    }
}
