package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 券核销检查请求
 */
@Data
public class GetCouponByVCodeRequest {
    private Long mallID;
    private String vCode;
    private Long mcShopID;
    private String crmShopID;
    private String devShopID;
}