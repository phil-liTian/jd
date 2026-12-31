package com.jd.paas.custom.service.core.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-03
 */
public class BIConditionModel {
    /**
     * 字段名称
     */
    @JsonProperty("Code")
    private String code;
    /**
     * in(包含),contains(包含 模糊搜索),equals(等于)
      */
    @JsonProperty("Operator")
    private String operator;

    /**
     * 数据类型
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 值
     */
    @JsonProperty("Values")
    private List<String> values;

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

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public List<String> getValues() {
        return values;
    }

    public void setValues(List<String> values) {
        this.values = values;
    }
}
