package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 券核销请求
 */
@Data
public class UseCouponRequest {
    private Long mallID;
    private Integer verification;
    private String vCode;
    private Long mcShopID;
    private String crmShopID;
    private String devShopID;
    private String posid;
    private String tradeSerialNo;
    private String orderNo;
    private String thirdOperator;
}