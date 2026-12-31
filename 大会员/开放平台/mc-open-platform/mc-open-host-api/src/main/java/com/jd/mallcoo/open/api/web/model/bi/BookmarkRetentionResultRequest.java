package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 留存结果请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BookmarkRetentionResultRequest extends BaseBookmarkRequest {
    /**
     * 分组条件
     */
    @JsonProperty("SelectedGroup")
    private SelectedGroup selectedGroup;

    /**
     * 筛选条件
     */
    @JsonProperty("ConditionGroup")
    private ConditionGroup conditionGroup;

    /**
     * 初始行为事件及条件
     */
    @JsonProperty("SelectedEvents")
    private SelectedEvent[] selectedEvents;

    /**
     * 后续行为事件及条件
     */
    @JsonProperty("SelectedFollowEvents")
    private SelectedEvent[] selectedFollowEvents;

    /**
     * 留存时间
     */
    @JsonProperty("Duration")
    private int duration;

    /**
     * 时间维度
     */
    @JsonProperty("TimeDimension")
    private String timeDimension;
}
