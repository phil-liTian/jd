package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 事件结果请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BookmarkEventResultRequest extends BaseBookmarkRequest {
    /**
     * 分组条件
     */
    @JsonProperty("SelectedGroups")
    private SelectedGroup[] selectedGroups;

    /**
     * 筛选条件
     */
    @JsonProperty("ConditionGroup")
    private ConditionGroup conditionGroup;
}
