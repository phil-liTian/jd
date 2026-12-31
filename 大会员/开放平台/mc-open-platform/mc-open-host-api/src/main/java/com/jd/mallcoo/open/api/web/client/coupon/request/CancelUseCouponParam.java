package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 核销撤销接口V2请求
 */
@Data
public class CancelUseCouponParam {
    private Long mallID;
    private String changePeople;
    private Long changePeopleID;
    private List<CancelUseCouponItem> couponInfoList;
}