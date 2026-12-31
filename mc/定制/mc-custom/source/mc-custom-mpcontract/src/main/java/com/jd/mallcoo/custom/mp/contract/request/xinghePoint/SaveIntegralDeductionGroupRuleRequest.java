package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;


import com.jd.mallcoo.custom.mp.contract.base.BaseGroupIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.IntegralDeductionGroupCardRuleDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class SaveIntegralDeductionGroupRuleRequest extends BaseGroupIDRequest {

    /// <summary>
    /// 整单折扣比率
    /// </summary>
    @ApiModelProperty(value = "整单折扣比率")
    private double orderDeductionRatio;
    /// <summary>
    /// 最低订单金额
    /// </summary>
    @ApiModelProperty(value = "最低订单金额")
    private double minOrderAmount;

    /// <summary>
    /// 等级规则
    /// </summary>
    @ApiModelProperty(value = "等级规则")
    private List<IntegralDeductionGroupCardRuleDto> groupCardRules;


    public double getOrderDeductionRatio() {
        return orderDeductionRatio;
    }

    public void setOrderDeductionRatio(double orderDeductionRatio) {
        this.orderDeductionRatio = orderDeductionRatio;
    }

    public double getMinOrderAmount() {
        return minOrderAmount;
    }

    public void setMinOrderAmount(double minOrderAmount) {
        this.minOrderAmount = minOrderAmount;
    }

    public List<IntegralDeductionGroupCardRuleDto> getGroupCardRules() {
        return groupCardRules;
    }

    public void setGroupCardRules(List<IntegralDeductionGroupCardRuleDto> groupCardRules) {
        this.groupCardRules = groupCardRules;
    }
}
