package com.jd.mallcoo.open.api.web.model.shopping;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取子分类列表参数
 */
@Data
public class GetChildrenCategoryListParam {
    /**
     * 上级分类ID
     */
    @JsonProperty("ParentID")
    private Long parentID;
}
