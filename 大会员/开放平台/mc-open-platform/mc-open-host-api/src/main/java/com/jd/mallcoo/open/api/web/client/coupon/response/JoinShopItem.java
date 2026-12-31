package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 参与的商户项
 */
@Data
public class JoinShopItem {
    private Long shopID;
    private String shopName;
    private String logo;
}