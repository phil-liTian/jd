package com.jd.mallcoo.open.api.web.client.shopping.request;

import lombok.Data;

/**
 * 获取子级分类请求
 */
@Data
public class GetChildrenCategoryRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 父级分类ID
     */
    private Long parentId;
}