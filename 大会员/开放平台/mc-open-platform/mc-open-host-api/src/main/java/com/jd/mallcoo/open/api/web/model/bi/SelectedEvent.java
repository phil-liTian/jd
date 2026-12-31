package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 选中的事件
 */
@Data
public class SelectedEvent {
    /**
     * 事件代码
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 选中的字段
     */
    @JsonProperty("SelectedFields")
    private String[] selectedFields;

    /**
     * 条件组
     */
    @JsonProperty("ConditionGroups")
    private ConditionGroup conditionGroups;
}
