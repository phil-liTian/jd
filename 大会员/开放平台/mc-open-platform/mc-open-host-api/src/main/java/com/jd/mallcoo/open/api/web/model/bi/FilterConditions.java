package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 模板分析API输出-筛选条件
 */
@Data
public class FilterConditions {
    /**
     * 对应模板的controlType为filter的code
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 条件数组
     */
    @JsonProperty("Conditions")
    private Condition[] conditions;
}
