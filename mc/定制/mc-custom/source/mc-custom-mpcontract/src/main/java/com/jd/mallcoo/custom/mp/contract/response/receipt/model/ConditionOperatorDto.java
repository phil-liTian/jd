package com.jd.mallcoo.custom.mp.contract.response.receipt.model;


import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ConditionOperatorDto {
    /**
     * 操作符 and|or
     */
    @ApiModelProperty(value = "操作符 and|or")
    private String operator;

    /**
     * 条件组
     */
    @ApiModelProperty(value = "条件组")
    private List<ConditionValueDto> conditions;

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public List<ConditionValueDto> getConditions() {
        return conditions;
    }

    public void setConditions(List<ConditionValueDto> conditions) {
        this.conditions = conditions;
    }
}
