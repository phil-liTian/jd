package com.jd.mallcoo.custom.pojo.mongo.custom.receipt.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class ConditionOperator {
    /**
     * 操作符 and|or
     */
    @Field("Operator")
    private String operator;

    /**
     * 条件组
     */
    @Field("Conditions")
    private List<ConditionValue> conditions;

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public List<ConditionValue> getConditions() {
        return conditions;
    }

    public void setConditions(List<ConditionValue> conditions) {
        this.conditions = conditions;
    }
}
