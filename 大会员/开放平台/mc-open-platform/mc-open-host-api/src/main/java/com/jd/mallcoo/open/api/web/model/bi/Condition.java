package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 条件
 */
@Data
public class Condition {
    /**
     * 条件代码
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 操作符
     */
    @JsonProperty("Operator")
    private String operator;

    /**
     * 条件值
     */
    @JsonProperty("Values")
    private String[] values;
}
