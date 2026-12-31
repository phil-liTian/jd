package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 关联结果请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BookmarkAssociationResultRequest extends BaseBookmarkRequest {
    /**
     * 筛选条件
     */
    @JsonProperty("ConditionGroup")
    private ConditionGroup conditionGroup;
}
