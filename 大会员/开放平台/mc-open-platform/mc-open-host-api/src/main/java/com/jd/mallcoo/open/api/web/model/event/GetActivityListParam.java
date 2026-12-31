package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取活动列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetActivityListParam {
    /**
     * 活动分类ID
     */
    @JsonProperty("ActivityCategoryID")
    private Long activityCategoryID;

    /**
     * 活动子分类ID
     */
    @JsonProperty("ActivitySubCategoryID")
    private Long activitySubCategoryID;

    /**
     * 排序字段
     */
    @JsonProperty("SortField")
    private Integer sortField;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 状态
     */
    @JsonProperty("State")
    private Integer state;
}
