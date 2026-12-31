package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 条件组
 */
@Data
public class ConditionGroup {
    /**
     * 操作符
     */
    @JsonProperty("Operator")
    private String operator;

    /**
     * 条件数组
     */
    @JsonProperty("Conditions")
    private Condition[] conditions;
}
