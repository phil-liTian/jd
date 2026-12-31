package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 核销商家
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class JoinShop {

    /**
     * 商家ID
     */
    private Long shopID;

    /**
     * 商家名称
     */
    private String shopName;

    /**
     * 商家Logo
     */
    private String logo;
}
