package com.jd.mallcoo.open.api.web.model.shopping;

import lombok.Data;

/**
 * 获取父级分类请求
 */
@Data
public class GetParentCategoryRequest {
    /**
     * 商场ID
     */
    private Long mallId;
}
