package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;
import java.util.List;

/**
 * 模板结果请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BookmarkTemplateResultRequest extends BaseBookmarkRequest {
    /**
     * 筛选条件
     */
    @JsonProperty("FilterConditions")
    private List<FilterConditions> filterConditions;

    /**
     * 分组条件
     */
    @JsonProperty("SelectedGroups")
    private SelectedGroup[] selectedGroups;

    /**
     * 页面大小
     */
    @JsonProperty("PageSize")
    private int pageSize;

    /**
     * 页码
     */
    @JsonProperty("PageNum")
    private int pageNum;
}
