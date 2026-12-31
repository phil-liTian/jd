package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 属性结果请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BookmarkAttributeResultRequest extends BaseBookmarkRequestAttr {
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

    /**
     * 前多少条数据（默认0，不限制）
     */
    @JsonProperty("Top")
    private int top;

    /**
     * 和Top一起使用，desc降序 asc升序
     */
    @JsonProperty("Direction")
    private String direction;
}
