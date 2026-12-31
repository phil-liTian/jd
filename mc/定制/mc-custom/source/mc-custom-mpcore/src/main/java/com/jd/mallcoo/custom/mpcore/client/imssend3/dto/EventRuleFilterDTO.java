package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import java.util.List;

/**
 * 事件规则过滤器
 */
public class EventRuleFilterDTO {

    /**
     * 汇总类型
     */
    private String sumType;

    /**
     * SM类型
     */
    private String smType;

    /**
     * 范围类型
     */
    private String rangeType;

    /**
     * 操作符
     */
    private String op;

    /**
     * 值列表
     */
    private List<String> values;

    /**
     * 范围固定值
     */
    private String rangeFixed;

    public String getSumType() {
        return sumType;
    }

    public void setSumType(String sumType) {
        this.sumType = sumType;
    }

    public String getSmType() {
        return smType;
    }

    public void setSmType(String smType) {
        this.smType = smType;
    }

    public String getRangeType() {
        return rangeType;
    }

    public void setRangeType(String rangeType) {
        this.rangeType = rangeType;
    }

    public String getOp() {
        return op;
    }

    public void setOp(String op) {
        this.op = op;
    }

    public List<String> getValues() {
        return values;
    }

    public void setValues(List<String> values) {
        this.values = values;
    }

    public String getRangeFixed() {
        return rangeFixed;
    }

    public void setRangeFixed(String rangeFixed) {
        this.rangeFixed = rangeFixed;
    }
}