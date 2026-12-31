package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import java.util.List;

/**
 * 发送事件条件组
 */
public class SendEventConditionGroupDTO {

    /**
     * 操作符（and/or）
     */
    private String operator;

    /**
     * 条件列表
     */
    private List<ConditionDTO> conditions;

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public List<ConditionDTO> getConditions() {
        return conditions;
    }

    public void setConditions(List<ConditionDTO> conditions) {
        this.conditions = conditions;
    }
}