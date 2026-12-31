package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import lombok.Data;

/**
 * 商场商户响应
 * 对应 C#: MallShopResponse
 */
@Data
public class MallShopResponse {

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 商户Logo
     */
    private String logo;

    /**
     * 状态
     */
    private Integer status;
}
