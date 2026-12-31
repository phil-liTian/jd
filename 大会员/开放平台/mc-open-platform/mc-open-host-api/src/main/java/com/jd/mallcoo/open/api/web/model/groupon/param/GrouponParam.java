package com.jd.mallcoo.open.api.web.model.groupon.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 团购列表参数
 */
@Data
public class GrouponParam {
    /**
     * 分类ID
     */
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /**
     * 每页数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    private Integer tuanType;
}
