package com.jd.mallcoo.open.api.web.client.shopping.request;

import lombok.Data;

/**
 * 获取商品列表请求
 */
@Data
public class GetProductListRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 分类ID
     */
    private Long categoryId;

    /**
     * 页码
     */
    private Integer pageIndex = 1;

    /**
     * 每页数量
     */
    private Integer pageSize = 20;
}