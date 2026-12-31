package com.jd.mallcoo.mp.common.client.shoppingmall.dto.request;

import lombok.Data;

/**
 * 商场商户请求
 * 对应 C#: MallShopRequest
 */
@Data
public class MallShopRequest {

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 页码
     */
    private Integer pageIndex;

    /**
     * 每页数量
     */
    private Integer pageSize;

    /**
     * 关键字
     */
    private String keyword;

    /**
     * 状态
     */
    private Integer status;
}
