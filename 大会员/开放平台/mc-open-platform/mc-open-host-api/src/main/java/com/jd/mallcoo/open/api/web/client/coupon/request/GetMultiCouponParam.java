package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 批量发券请求
 */
@Data
public class GetMultiCouponParam {
    private Long mallID;
    private Integer changePlatform;
    private List<GetCouponUserInfo> userList;
}