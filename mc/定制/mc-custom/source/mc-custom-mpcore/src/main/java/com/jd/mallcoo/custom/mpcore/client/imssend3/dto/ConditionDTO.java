package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import java.util.List;

/**
 * 条件
 */
public class ConditionDTO {

    /**
     * 条件代码
     */
    private String code;

    /**
     * 操作符
     */
    private String operator;

    /**
     * 值列表
     */
    private List<String> values;

    /**
     * 周期
     */
    private String cycle;

    /**
     * 相对状态
     */
    private String relativeState;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public List<String> getValues() {
        return values;
    }

    public void setValues(List<String> values) {
        this.values = values;
    }

    public String getCycle() {
        return cycle;
    }

    public void setCycle(String cycle) {
        this.cycle = cycle;
    }

    public String getRelativeState() {
        return relativeState;
    }

    public void setRelativeState(String relativeState) {
        this.relativeState = relativeState;
    }
}